using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Claims;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

public class AuthController : Controller
{
    private const string MensajeCredencialesInvalidas = "Usuario o contraseña incorrectos.";
    private const int FallosParaPausa = 5;
    private const int MinutosPausaBase = 5;
    private const int MinutosPausaMaxima = 60;
    private const int LongitudMinimaPassword = 12;

    // Hash falso: se verifica cuando el usuario no existe para que la respuesta tarde lo mismo
    // y no se pueda descubrir qué usuarios existen midiendo el tiempo.
    private static readonly string HashFalso = BCrypt.Net.BCrypt.HashPassword("hash-falso-no-usar", 12);

    private sealed class EstadoIntentos
    {
        public int Fallos;
        public int Pausas;
        public DateTime PausadoHastaUtc;
        public DateTime UltimoUtc;
    }

    // Pausa por combinación usuario + IP (evita que un tercero deje sin acceso a una cuenta ajena)
    private static readonly ConcurrentDictionary<string, EstadoIntentos> Intentos = new();

    public static void ResetRateLimitsForTesting() => Intentos.Clear();

    private readonly MaomaoDbContext _context;
    private readonly ServicioCriptografico _cripto;
    private readonly ILogger<AuthController> _logger;

    public AuthController(MaomaoDbContext context, ServicioCriptografico cripto, ILogger<AuthController> logger)
    {
        _context = context;
        _cripto = cripto;
        _logger = logger;
    }

    [HttpGet("/login")]
    [HttpGet("/Auth/Login")]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("MapaEstaciones", "Operacion");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View("~/Views/Account/Login.cshtml");
    }

    [HttpPost("/login")]
    [HttpPost("/Auth/Login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(string nombre_usuario, string password, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        ViewData["LastUsername"] = nombre_usuario;

        if (string.IsNullOrWhiteSpace(nombre_usuario) || string.IsNullOrWhiteSpace(password))
        {
            ViewData["ErrorMessage"] = "Ingresa tu usuario y contraseña.";
            return View("~/Views/Account/Login.cshtml");
        }

        var usernameClean = nombre_usuario.Trim();
        if (usernameClean.Length > 50 || password.Length > 200)
        {
            ViewData["ErrorMessage"] = MensajeCredencialesInvalidas;
            return View("~/Views/Account/Login.cshtml");
        }

        var ipCliente = ObtenerIpCliente();
        var llave = $"{usernameClean.ToLowerInvariant()}|{ipCliente}";

        // 1. ¿Está en pausa temporal? (mismo mensaje exista o no el usuario)
        var minutosRestantes = MinutosDePausaRestantes(llave);
        if (minutosRestantes > 0)
        {
            ViewData["ErrorMessage"] = $"Acceso en pausa por seguridad. Intenta de nuevo en {minutosRestantes} min.";
            return View("~/Views/Account/Login.cshtml");
        }

        tbl_usuarios_empleados? usuario;
        try
        {
            usuario = await _context.tbl_usuarios_empleados
                .Include(u => u.Rol)
                    .ThenInclude(r => r!.RolPermisos)
                        .ThenInclude(rp => rp.Permiso)
                .FirstOrDefaultAsync(u => u.nombre_usuario == usernameClean);
        }
        catch (Exception ex)
        {
            // El detalle técnico queda en el log del servidor; el usuario nunca lo ve.
            _logger.LogError(ex, "Error de base de datos durante el inicio de sesión");
            ViewData["ErrorMessage"] = "Servicio no disponible por el momento. Inténtalo de nuevo en unos minutos.";
            return View("~/Views/Account/Login.cshtml");
        }

        // 2. Verificación SIEMPRE (con hash falso si el usuario no existe) para tiempo constante
        bool passwordValido = usuario != null
            ? _cripto.VerificarPassword(password, usuario.password_hash, usuario.password_salt)
            : _cripto.VerificarPassword(password, HashFalso);

        if (usuario == null || !passwordValido)
        {
            var pausaMinutos = RegistrarFallo(llave);

            if (usuario != null)
            {
                await RegistrarEventoBitacoraSeguroAsync(
                    usuario.id_usuario, ipCliente, "LOGIN_FALLIDO",
                    $"Intento fallido de contraseña de {usuario.nombre_usuario} desde {ipCliente}");

                if (pausaMinutos > 0)
                {
                    await RegistrarEventoBitacoraSeguroAsync(
                        usuario.id_usuario, ipCliente, "ACCESO_PAUSADO",
                        $"Acceso de {usuario.nombre_usuario} pausado {pausaMinutos} min tras {FallosParaPausa} intentos fallidos desde {ipCliente}");
                }
            }

            ViewData["ErrorMessage"] = pausaMinutos > 0
                ? $"Acceso en pausa por seguridad. Intenta de nuevo en {pausaMinutos} min."
                : MensajeCredencialesInvalidas;
            return View("~/Views/Account/Login.cshtml");
        }

        // 3. Contraseña correcta pero cuenta desactivada por un administrador (mensaje genérico)
        if (!usuario.es_activo)
        {
            await RegistrarEventoBitacoraSeguroAsync(
                usuario.id_usuario, ipCliente, "ACCESO_DENEGADO",
                $"Intento de inicio de sesión en cuenta desactivada ({usuario.nombre_usuario})");

            ViewData["ErrorMessage"] = MensajeCredencialesInvalidas;
            return View("~/Views/Account/Login.cshtml");
        }

        // 4. Autenticación exitosa
        Intentos.TryRemove(llave, out _);

        usuario.ultimo_login = DateTime.UtcNow;
        _context.tbl_usuarios_empleados.Update(usuario);
        await _context.SaveChangesAsync();

        await IniciarSesionAsync(usuario);

        var nombreRol = usuario.Rol?.nombre_rol ?? "Cajero de Mostrador";
        await RegistrarEventoBitacoraSeguroAsync(
            usuario.id_usuario, ipCliente, "LOGIN_EXITOSO",
            $"Autenticación exitosa de {usuario.nombre_usuario} ({usuario.nombre_completo}) [{nombreRol}]");

        // Si la cuenta todavía usa la contraseña semilla, se obliga a cambiarla antes de operar
        if (DebeCambiarPassword(usuario))
        {
            return RedirectToAction(nameof(CambiarPassword));
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        if (string.Equals(nombreRol, "Técnico de Soporte", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "SoporteAdmin");
        }

        return RedirectToAction("MapaEstaciones", "Operacion");
    }

    // Mantiene viva la sesión cuando el usuario responde "Sigo aquí" al aviso de inactividad
    [HttpGet("/Auth/KeepAlive")]
    [Authorize]
    public IActionResult KeepAlive()
    {
        Response.Headers["Cache-Control"] = "no-store";
        return NoContent();
    }

    [HttpGet("/Auth/CambiarPassword")]
    [Authorize]
    public IActionResult CambiarPassword()
    {
        ViewData["Obligatorio"] = User.HasClaim("debe_cambiar_password", "1");
        return View("~/Views/Account/CambiarPassword.cshtml");
    }

    [HttpPost("/Auth/CambiarPassword")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarPassword(string password_actual, string password_nueva, string password_confirmar)
    {
        ViewData["Obligatorio"] = User.HasClaim("debe_cambiar_password", "1");

        var idClaim = User.FindFirst("id_usuario")?.Value;
        if (!int.TryParse(idClaim, out int idUsuario))
        {
            return RedirectToAction(nameof(Login));
        }

        var usuario = await _context.tbl_usuarios_empleados
            .Include(u => u.Rol)
                .ThenInclude(r => r!.RolPermisos)
                    .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.id_usuario == idUsuario);

        if (usuario == null || string.IsNullOrEmpty(password_actual) ||
            !_cripto.VerificarPassword(password_actual, usuario.password_hash, usuario.password_salt))
        {
            ViewData["ErrorMessage"] = "La contraseña actual no es correcta.";
            return View("~/Views/Account/CambiarPassword.cshtml");
        }

        var error = ValidarPasswordNueva(password_nueva, password_confirmar, password_actual, usuario.nombre_usuario);
        if (error != null)
        {
            ViewData["ErrorMessage"] = error;
            return View("~/Views/Account/CambiarPassword.cshtml");
        }

        var (hash, salt) = _cripto.GenerarHashBcrypt(password_nueva);
        usuario.password_hash = hash;
        usuario.password_salt = salt;
        _context.tbl_usuarios_empleados.Update(usuario);
        await _context.SaveChangesAsync();

        await RegistrarEventoBitacoraSeguroAsync(
            usuario.id_usuario, ObtenerIpCliente(), "PASSWORD_CAMBIADA",
            $"{usuario.nombre_usuario} cambió su contraseña");

        // Nueva sesión sin la marca de cambio obligatorio (también renueva la emisión de la cookie)
        await IniciarSesionAsync(usuario);

        TempData["SuccessMessage"] = "Contraseña actualizada correctamente.";
        return RedirectToAction("MapaEstaciones", "Operacion");
    }

    [HttpPost("/logout")]
    [HttpPost("/Auth/Logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var idClaim = User.FindFirst("id_usuario")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.Identity.Name ?? "usuario";
            if (int.TryParse(idClaim, out int idUsuario))
            {
                await RegistrarEventoBitacoraSeguroAsync(
                    idUsuario, ObtenerIpCliente(), "LOGOUT", $"Cierre formal de sesión de usuario {username}");
            }
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // ---------------------------------------------------------------------------------------
    // Utilidades
    // ---------------------------------------------------------------------------------------

    private async Task IniciarSesionAsync(tbl_usuarios_empleados usuario)
    {
        var nombreRol = usuario.Rol?.nombre_rol ?? "Cajero de Mostrador";
        var permisos = usuario.Rol?.RolPermisos
            .Where(rp => rp.Permiso != null && !rp.eliminado && !rp.Permiso.eliminado)
            .Select(rp => rp.Permiso!.clave_permiso)
            .Distinct()
            .ToList() ?? new List<string>();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.id_usuario.ToString()),
            new("id_usuario", usuario.id_usuario.ToString()),
            new(ClaimTypes.Name, usuario.nombre_usuario),
            new("nombre_completo", usuario.nombre_completo),
            new(ClaimTypes.Email, usuario.correo_institucional),
            new(ClaimTypes.Role, nombreRol),
            new("iat_utc", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture))
        };

        if (DebeCambiarPassword(usuario))
        {
            claims.Add(new Claim("debe_cambiar_password", "1"));
        }

        foreach (var clavePermiso in permisos)
        {
            claims.Add(new Claim("Permiso", clavePermiso));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = false,
            IssuedUtc = DateTimeOffset.UtcNow,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15),
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            authProperties);
    }

    // Mantener las contraseñas configuradas (ADMINMAOMAO, CAJAMAOMAO, SUPERVISORMAOMAO) sin forzar cambio obligatorio al iniciar sesión.
    private static bool DebeCambiarPassword(tbl_usuarios_empleados usuario)
    {
        return false;
    }

    private static string? ValidarPasswordNueva(string? nueva, string? confirmar, string actual, string nombreUsuario)
    {
        if (string.IsNullOrEmpty(nueva) || nueva.Length < LongitudMinimaPassword)
            return $"La nueva contraseña debe tener al menos {LongitudMinimaPassword} caracteres.";
        if (nueva.Length > 100)
            return "La nueva contraseña es demasiado larga (máximo 100 caracteres).";
        if (!string.Equals(nueva, confirmar, StringComparison.Ordinal))
            return "La confirmación no coincide con la nueva contraseña.";
        if (string.Equals(nueva, actual, StringComparison.Ordinal))
            return "La nueva contraseña debe ser distinta de la actual.";
        if (!nueva.Any(char.IsUpper) || !nueva.Any(char.IsLower) || !nueva.Any(char.IsDigit))
            return "Usa al menos una mayúscula, una minúscula y un número.";
        if (nueva.Contains(nombreUsuario, StringComparison.OrdinalIgnoreCase))
            return "La contraseña no puede contener tu nombre de usuario.";
        return null;
    }

    private static int MinutosDePausaRestantes(string llave)
    {
        if (!Intentos.TryGetValue(llave, out var estado)) return 0;
        lock (estado)
        {
            var restante = estado.PausadoHastaUtc - DateTime.UtcNow;
            return restante > TimeSpan.Zero ? (int)Math.Ceiling(restante.TotalMinutes) : 0;
        }
    }

    // Devuelve los minutos de pausa aplicados (0 si todavía no se alcanza el umbral)
    private static int RegistrarFallo(string llave)
    {
        if (Intentos.Count > 5000)
        {
            var limite = DateTime.UtcNow.AddHours(-1);
            foreach (var par in Intentos)
            {
                if (par.Value.UltimoUtc < limite && par.Value.PausadoHastaUtc < DateTime.UtcNow)
                    Intentos.TryRemove(par.Key, out _);
            }
        }

        var estado = Intentos.GetOrAdd(llave, _ => new EstadoIntentos());
        lock (estado)
        {
            estado.UltimoUtc = DateTime.UtcNow;
            estado.Fallos++;

            if (estado.Fallos < FallosParaPausa) return 0;

            estado.Fallos = 0;
            estado.Pausas++;
            var minutos = Math.Min(MinutosPausaBase * (int)Math.Pow(2, estado.Pausas - 1), MinutosPausaMaxima);
            estado.PausadoHastaUtc = DateTime.UtcNow.AddMinutes(minutos);
            return minutos;
        }
    }

    // La bitácora nunca debe impedir un inicio/cierre de sesión ni exponer errores al usuario
    private async Task RegistrarEventoBitacoraSeguroAsync(int idUsuario, string ip, string tipoEvento, string detalles)
    {
        try
        {
            var bitacora = new tbl_bitacora_accesos
            {
                id_usuario = idUsuario,
                direccion_ip = ip,
                tipo_evento = tipoEvento,
                fecha_hora = DateTime.UtcNow,
                detalles = detalles.Length > 250 ? detalles[..250] : detalles,
                id_usuario_crea = idUsuario,
                fecha_creacion = DateTime.UtcNow,
                eliminado = false
            };

            _context.tbl_bitacora_accesos.Add(bitacora);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo registrar el evento {Evento} en la bitácora", tipoEvento);
        }
    }

    private string ObtenerIpCliente()
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (string.IsNullOrWhiteSpace(ip) || ip == "::1")
        {
            return "127.0.0.1";
        }
        return ip.Length > 45 ? ip[..45] : ip;
    }
}
