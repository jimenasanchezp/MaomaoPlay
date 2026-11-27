using System.Security.Claims;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class SoporteAdminController : Controller
{
    private readonly MaomaoDbContext _context;
    private readonly DatabaseProviderState _providerState;
    private readonly IConfiguration _configuration;

    public SoporteAdminController(MaomaoDbContext context, DatabaseProviderState providerState, IConfiguration configuration)
    {
        _context = context;
        _providerState = providerState;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? errorRbac = null)
    {
        if (!string.IsNullOrWhiteSpace(errorRbac))
        {
            TempData["ErrorMessage"] = errorRbac;
        }

        var equipos = await _context.tbl_equipos
            .Include(e => e.EstatusEquipo)
            .OrderBy(e => e.id_equipo)
            .ToListAsync();

        var clientes = await _context.tbl_clientes
            .OrderBy(c => c.gamertag)
            .ToListAsync();

        var ultimasRentas = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .OrderByDescending(r => r.fecha_hora_inicio)
            .Take(20)
            .ToListAsync();

        var mantenimientos = await _context.tbl_mantenimiento
            .Include(m => m.Equipo)
            .Include(m => m.UsuarioTecnico)
            .OrderByDescending(m => m.fecha_ingreso)
            .Take(10)
            .ToListAsync();

        var reportesDanos = await _context.tbl_reportes_danos
            .Include(d => d.Equipo)
            .Include(d => d.Cliente)
            .Include(d => d.UsuarioReporta)
            .OrderByDescending(d => d.fecha_reporte)
            .Take(10)
            .ToListAsync();

        var roles = await _context.tbl_roles
            .Include(r => r.RolPermisos)
                .ThenInclude(rp => rp.Permiso)
            .OrderBy(r => r.id_rol)
            .ToListAsync();

        var empleados = await _context.tbl_usuarios_empleados
            .Include(u => u.Rol)
            .OrderBy(u => u.id_usuario)
            .ToListAsync();

        ViewBag.Equipos = equipos;
        ViewBag.Clientes = clientes;
        ViewBag.UltimasRentas = ultimasRentas;
        ViewBag.Mantenimientos = mantenimientos;
        ViewBag.ReportesDanos = reportesDanos;
        ViewBag.Roles = roles;
        ViewBag.Empleados = empleados;
        ViewBag.ActiveProvider = _providerState.ActiveProvider;
        ViewBag.IsPostgres = _providerState.IsPostgres;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarIncidencia(
        int id_equipo,
        int id_cliente,
        string periferico_afectado,
        string descripcion_dano,
        decimal monto_cobrado,
        string tipo_mantenimiento = "Correctivo",
        bool bloquear_estacion = true)
    {
        var equipo = await _context.tbl_equipos.FindAsync(id_equipo);
        if (equipo == null)
        {
            TempData["ErrorMessage"] = "La estación seleccionada no existe.";
            return RedirectToAction(nameof(Index));
        }

        int idUsuarioActual = ObtenerIdUsuarioActual();

        // 1. Registrar reporte de daño a periférico
        var dano = new tbl_reportes_danos
        {
            id_equipo = id_equipo,
            id_cliente = id_cliente,
            id_usuario_reporta = idUsuarioActual,
            periferico_afectado = string.IsNullOrWhiteSpace(periferico_afectado) ? "Periférico de Estación" : periferico_afectado.Trim(),
            descripcion_dano = string.IsNullOrWhiteSpace(descripcion_dano) ? "Incidencia reportada en soporte técnico" : descripcion_dano.Trim(),
            monto_cobrado = Math.Max(0m, monto_cobrado),
            fecha_reporte = DateTime.UtcNow,
            es_pagado = monto_cobrado <= 0m
        };
        _context.tbl_reportes_danos.Add(dano);

        // 2. Registrar orden de mantenimiento vinculada
        var mantenimiento = new tbl_mantenimiento
        {
            id_equipo = id_equipo,
            id_usuario_tecnico = idUsuarioActual,
            tipo_mantenimiento = tipo_mantenimiento == "Preventivo" ? "Preventivo" : "Correctivo",
            descripcion_problema = $"{dano.periferico_afectado}: {dano.descripcion_dano}",
            acciones_realizadas = "Estación bloqueada para revisión técnica y reemplazo de componente.",
            costo_reparacion = Math.Max(0m, monto_cobrado),
            fecha_ingreso = DateTime.UtcNow,
            fecha_entrega = null
        };
        if (mantenimiento.descripcion_problema.Length > 250)
        {
            mantenimiento.descripcion_problema = mantenimiento.descripcion_problema[..250];
        }
        _context.tbl_mantenimiento.Add(mantenimiento);

        // 3. Bloquear estación en tbl_equipos (id_estatus_equipo = 4 "En Mantenimiento")
        if (bloquear_estacion)
        {
            var estatusMant = await _context.tbl_cat_estatus_equipo
                .FirstOrDefaultAsync(s => s.nombre_estatus == "En Mantenimiento");
            equipo.id_estatus_equipo = estatusMant?.id_estatus_equipo ?? 4;
            _context.tbl_equipos.Update(equipo);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Incidencia registrada en {equipo.codigo_equipo} ({dano.periferico_afectado} · ${dano.monto_cobrado:F2} MXN) y estación puesta En Mantenimiento.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LiberarEstacion(int id_equipo)
    {
        var equipo = await _context.tbl_equipos.FindAsync(id_equipo);
        if (equipo != null)
        {
            var estatusDisp = await _context.tbl_cat_estatus_equipo
                .FirstOrDefaultAsync(s => s.nombre_estatus == "Disponible");
            equipo.id_estatus_equipo = estatusDisp?.id_estatus_equipo ?? 1;
            _context.tbl_equipos.Update(equipo);

            var mantAbiertos = await _context.tbl_mantenimiento
                .Where(m => m.id_equipo == id_equipo && m.fecha_entrega == null)
                .ToListAsync();

            foreach (var m in mantAbiertos)
            {
                m.fecha_entrega = DateTime.UtcNow;
                _context.tbl_mantenimiento.Update(m);
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Estación {equipo.codigo_equipo} liberada y marcada como DISPONIBLE.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SoloAdministradorGeneral]
    public async Task<IActionResult> HotSwap(string? targetProvider = null, string? returnUrl = null)
    {
        string candidato = !string.IsNullOrWhiteSpace(targetProvider)
            ? (string.Equals(targetProvider, "PostgreSQL", StringComparison.OrdinalIgnoreCase) ? "PostgreSQL" : "SqlServer")
            : (_providerState.IsPostgres ? "SqlServer" : "PostgreSQL");

        // Validar conectividad y existencia del esquema antes de conmutar en vivo (evita caída HTTP 500)
        try
        {
            if (string.Equals(candidato, "PostgreSQL", StringComparison.OrdinalIgnoreCase))
            {
                var pgConnStr = _configuration.GetConnectionString("PostgreSQL");
                await using var pgConn = new NpgsqlConnection(pgConnStr);
                await pgConn.OpenAsync();
                await using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM tbl_usuarios_empleados;", pgConn);
                await cmd.ExecuteScalarAsync();
            }
            else
            {
                var sqlConnStr = _configuration.GetConnectionString("SqlServer");
                await using var sqlConn = new SqlConnection(sqlConnStr);
                await sqlConn.OpenAsync();
                await using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.tbl_usuarios_empleados;", sqlConn);
                await cmd.ExecuteScalarAsync();
            }
        }
        catch (PostgresException pgEx) when (pgEx.SqlState == "28P01")
        {
            TempData["ErrorMessage"] =
                "Hot Swap cancelado (Se mantuvo SQL Server activo): PostgreSQL rechazó la contraseña del usuario 'postgres' (Código 28P01). Actualiza 'Password=...' en appsettings.json con tu contraseña real de PostgreSQL 18.";
            return RedirectAfterHotSwap(returnUrl);
        }
        catch (PostgresException pgEx) when (pgEx.SqlState == "3D000")
        {
            TempData["ErrorMessage"] =
                "Hot Swap cancelado (Se mantuvo SQL Server activo): La base de datos 'maomaoplaydb' aún no existe en PostgreSQL 18 (Código 3D000). Ejecuta subir_postgresql.bat o maomao_postgresql_v2.sql en pgAdmin 4.";
            return RedirectAfterHotSwap(returnUrl);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] =
                $"Hot Swap cancelado (Se mantuvo {_providerState.ActiveProvider} activo): No fue posible conectar con {candidato}. Detalle: {ex.Message}";
            return RedirectAfterHotSwap(returnUrl);
        }

        var nuevoMotor = _providerState.SwitchProvider(candidato);
        TempData["SuccessMessage"] = $"Hot Swap Multi-SGBD ejecutado en caliente: Motor activo conmutado a {_providerState.DisplayName} ({nuevoMotor}).";

        return RedirectAfterHotSwap(returnUrl);
    }

    private IActionResult RedirectAfterHotSwap(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    private int ObtenerIdUsuarioActual()
    {
        var claim = User.FindFirst("id_usuario")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out int id) && id > 0 ? id : 1;
    }
}
