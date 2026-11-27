using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MaomaoPlay.Web.Security;

/// <summary>
/// Atributo de autorización estricta para acciones exclusivas de Administrador General (Details y Hot Swap).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class SoloAdministradorGeneralAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true)
        {
            context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                controller = "Auth",
                action = "Login"
            }));
            return;
        }

        if (!user.IsInRole("Administrador General"))
        {
            context.HttpContext.Items["RbacDeniedMessage"] =
                "Acceso restringido: Solo el rol 'Administrador General' puede consultar la Auditoría Inmutable (Details) o ejecutar el Hot Swap SGBD.";
            context.Result = new RedirectToRouteResult(new RouteValueDictionary(new
            {
                controller = "Operacion",
                action = "MapaEstaciones",
                accesoDenegado = true
            }));
        }
    }
}

/// <summary>
/// Middleware RBAC. Aplica en el SERVIDOR (no solo ocultando el menú):
///  1. Autenticación obligatoria en toda ruta privada.
///  2. Controladores de seguridad (usuarios, roles, permisos, bitácora): solo Administrador General.
///  3. Controladores de dinero y tarifas: lectura para otros roles, modificación solo Administrador General.
///  4. Controladores de hardware: solo lectura para Cajero.
///  5. Cambio de contraseña obligatorio cuando la cuenta aún usa la clave semilla.
/// </summary>
public class MiddlewareRBAC
{
    private const string RolAdmin = "Administrador General";
    private const string RolCajero = "Cajero de Mostrador";
    private const string RolTecnico = "Técnico de Soporte";

    // Solo Administrador General: cualquier acción.
    private static readonly HashSet<string> SoloAdmin = new(StringComparer.OrdinalIgnoreCase)
    {
        "UsuariosEmpleados", "Roles", "Permisos", "RolPermisos"
    };

    // Dinero y tarifas: otros roles solo pueden consultar (Index).
    private static readonly HashSet<string> DineroSoloLectura = new(StringComparer.OrdinalIgnoreCase)
    {
        "Ventas", "DetalleVenta", "Pagos", "RentasTiempo", "TarifasTiempo",
        "CatMetodosPago", "CatEstatusRenta", "Productos"
    };

    // Hardware y soporte: el Cajero solo puede consultar (Index).
    private static readonly HashSet<string> HardwareSoloLecturaCajero = new(StringComparer.OrdinalIgnoreCase)
    {
        "Equipos", "Juegos", "EquipoJuegos", "Mantenimiento", "ReportesDanos",
        "CatTiposEquipo", "CatEstatusEquipo", "CatCategoriasJuego"
    };

    private readonly RequestDelegate _next;

    public MiddlewareRBAC(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Archivos estáticos y ruta pública de login
        if (EsRutaPublica(path))
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated != true)
        {
            context.Response.Redirect("/login");
            return;
        }

        // Cuenta con contraseña semilla: obligar a cambiarla antes de operar
        if (context.User.HasClaim("debe_cambiar_password", "1") && !EsRutaCambioPassword(path))
        {
            context.Response.Redirect("/Auth/CambiarPassword");
            return;
        }

        var rol = context.User.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        var esAdmin = string.Equals(rol, RolAdmin, StringComparison.OrdinalIgnoreCase);
        var esCajero = string.Equals(rol, RolCajero, StringComparison.OrdinalIgnoreCase);
        var esTecnico = string.Equals(rol, RolTecnico, StringComparison.OrdinalIgnoreCase);

        var action = context.GetRouteValue("action")?.ToString() ?? string.Empty;
        var controller = context.GetRouteValue("controller")?.ToString() ?? string.Empty;

        bool esAccionDetails = string.Equals(action, "Details", StringComparison.OrdinalIgnoreCase)
                               || path.Contains("/Details", StringComparison.OrdinalIgnoreCase);
        bool esHotSwap = string.Equals(action, "HotSwap", StringComparison.OrdinalIgnoreCase)
                         || path.Contains("/HotSwap", StringComparison.OrdinalIgnoreCase);

        if (!esAdmin)
        {
            if (esAccionDetails || esHotSwap)
            {
                Denegar(context, "Solo el Administrador General tiene acceso a Auditoría Inmutable y Hot Swap.");
                return;
            }

            if (SoloAdmin.Contains(controller))
            {
                Denegar(context, "Esta sección es exclusiva del Administrador General.");
                return;
            }

            // La bitácora es de solo lectura para todos y solo consultable por el administrador
            if (string.Equals(controller, "BitacoraAccesos", StringComparison.OrdinalIgnoreCase))
            {
                Denegar(context, "La bitácora de accesos es exclusiva del Administrador General.");
                return;
            }

            bool esConsulta = string.Equals(action, "Index", StringComparison.OrdinalIgnoreCase)
                              && HttpMethods.IsGet(context.Request.Method);

            if (DineroSoloLectura.Contains(controller) && !esConsulta)
            {
                Denegar(context, "Solo el Administrador General puede modificar ventas, pagos, tarifas y productos.");
                return;
            }

            if (esCajero && HardwareSoloLecturaCajero.Contains(controller) && !esConsulta)
            {
                Denegar(context, "El Cajero solo puede consultar equipos y mantenimiento. Usa Soporte para reportar incidencias.");
                return;
            }
        }

        // Técnico de Soporte: sin acceso al POS ni a dinero
        if (esTecnico)
        {
            if (string.Equals(controller, "Pos", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(controller, "Ventas", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(controller, "Pagos", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Redirect("/SoporteAdmin/Index?errorRbac=El+Tecnico+de+Soporte+no+tiene+permiso+para+el+modulo+POS");
                return;
            }
        }

        await _next(context);
    }

    private static void Denegar(HttpContext context, string mensaje)
    {
        context.Response.Redirect("/Operacion/MapaEstaciones?errorRbac=" + Uri.EscapeDataString(mensaje));
    }

    private static bool EsRutaCambioPassword(string path)
    {
        return path.StartsWith("/Auth/CambiarPassword", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/Auth/Logout", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/logout", StringComparison.OrdinalIgnoreCase);
    }

    private static bool EsRutaPublica(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;

        return path.StartsWith("/login", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/Auth/Login", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/css/", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/js/", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/lib/", StringComparison.OrdinalIgnoreCase)
               || path.StartsWith("/img/", StringComparison.OrdinalIgnoreCase)
               || path.Equals("/favicon.ico", StringComparison.OrdinalIgnoreCase);
    }
}
