using System.Security.Claims;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class OperacionController : Controller
{
    private readonly MaomaoDbContext _context;

    public OperacionController(MaomaoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> MapaEstaciones(string? errorRbac = null)
    {
        if (!string.IsNullOrWhiteSpace(errorRbac))
        {
            TempData["ErrorMessage"] = errorRbac;
        }

        var equipos = await _context.tbl_equipos
            .AsNoTracking()
            .Include(e => e.TipoEquipo)
            .Include(e => e.EstatusEquipo)
            .OrderBy(e => e.id_equipo)
            .ToListAsync();

        // Rentas activas (1) o pausadas (2)
        var rentasActivas = await _context.tbl_rentas_tiempo
            .AsNoTracking()
            .Include(r => r.Cliente)
            .Include(r => r.Tarifa)
            .Include(r => r.EstatusRenta)
            .Where(r => r.id_estatus_renta == 1 || r.id_estatus_renta == 2)
            .OrderByDescending(r => r.fecha_hora_inicio)
            .ToListAsync();

        var idsRentasActivas = rentasActivas.Select(r => r.id_renta).ToList();
        var rentasYaCobradas = await _context.tbl_ventas
            .AsNoTracking()
            .Where(v => v.id_renta.HasValue && idsRentasActivas.Contains(v.id_renta.Value))
            .Select(v => v.id_renta!.Value)
            .Distinct()
            .ToListAsync();

        var clientes = await _context.tbl_clientes
            .AsNoTracking()
            .OrderBy(c => c.gamertag)
            .ToListAsync();

        var tarifas = await _context.tbl_tarifas_tiempo
            .AsNoTracking()
            .Where(t => t.es_activo)
            .OrderBy(t => t.minutos_duracion)
            .ToListAsync();

        var productos = await _context.tbl_productos
            .AsNoTracking()
            .Where(p => p.es_activo)
            .OrderBy(p => p.nombre_producto)
            .ToListAsync();

        var metodosPago = await _context.tbl_cat_metodos_pago
            .AsNoTracking()
            .OrderBy(m => m.id_metodo_pago)
            .ToListAsync();

        var ultimosDanos = await _context.tbl_reportes_danos
            .AsNoTracking()
            .Include(d => d.Equipo)
            .Where(d => !d.es_pagado)
            .OrderByDescending(d => d.fecha_reporte)
            .ToListAsync();

        var ultimosMantenimientos = await _context.tbl_mantenimiento
            .AsNoTracking()
            .Where(m => m.fecha_entrega == null)
            .OrderByDescending(m => m.fecha_ingreso)
            .ToListAsync();

        ViewBag.RentasActivas = rentasActivas;
        ViewBag.RentasYaCobradas = rentasYaCobradas;
        ViewBag.Clientes = clientes;
        ViewBag.Tarifas = tarifas;
        ViewBag.Productos = productos;
        ViewBag.MetodosPago = metodosPago;
        ViewBag.UltimosDanos = ultimosDanos;
        ViewBag.UltimosMantenimientos = ultimosMantenimientos;

        return View(equipos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarRenta(int id_equipo, int id_cliente, int id_tarifa)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        var equipo = await _context.tbl_equipos
            .Include(e => e.EstatusEquipo)
            .FirstOrDefaultAsync(e => e.id_equipo == id_equipo);
        var tarifa = await _context.tbl_tarifas_tiempo.FindAsync(id_tarifa);
        var cliente = await _context.tbl_clientes.FindAsync(id_cliente);

        if (equipo == null || tarifa == null || cliente == null)
        {
            TempData["ErrorMessage"] = "Datos incompletos para iniciar la renta.";
            return RedirectToAction(nameof(MapaEstaciones));
        }

        // Guardas anti-doble renta / estación ocupada o en mantenimiento
        bool yaTieneRentaActiva = await _context.tbl_rentas_tiempo
            .AnyAsync(r => r.id_equipo == id_equipo && (r.id_estatus_renta == 1 || r.id_estatus_renta == 2));

        if (yaTieneRentaActiva || equipo.id_estatus_equipo != 1)
        {
            TempData["ErrorMessage"] = $"La estación {equipo.codigo_equipo} ya no está disponible para iniciar una renta.";
            return RedirectToAction(nameof(MapaEstaciones));
        }

        int idUsuarioCajero = ObtenerIdUsuarioActual();
        int maxIdRenta = await _context.tbl_rentas_tiempo.IgnoreQueryFilters().MaxAsync(r => (int?)r.id_renta) ?? 0;
        string folio = $"REN-{DateTime.UtcNow.Year}-{maxIdRenta + 1:D4}";

        var nuevaRenta = new tbl_rentas_tiempo
        {
            folio_renta = folio,
            id_equipo = equipo.id_equipo,
            id_cliente = cliente.id_cliente,
            id_tarifa = tarifa.id_tarifa,
            id_usuario_cajero = idUsuarioCajero,
            id_estatus_renta = 1, // Activa (Jugando)
            fecha_hora_inicio = DateTime.UtcNow,
            fecha_hora_fin = null,
            minutos_contratados = tarifa.minutos_duracion,
            minutos_consumidos = 0,
            monto_tiempo = tarifa.precio
        };

        _context.tbl_rentas_tiempo.Add(nuevaRenta);

        var estatusOcupado = await _context.tbl_cat_estatus_equipo
            .FirstOrDefaultAsync(s => s.nombre_estatus == "Ocupado");
        equipo.id_estatus_equipo = estatusOcupado?.id_estatus_equipo ?? 2;
        _context.tbl_equipos.Update(equipo);

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        TempData["SuccessMessage"] = $"Renta {folio} iniciada en {equipo.codigo_equipo} para @{cliente.gamertag} ({tarifa.nombre_tarifa}).";
        return RedirectToAction(nameof(MapaEstaciones));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PausarRenta(int id_renta)
    {
        var result = await EjecutarPausaRentaAsync(id_renta);
        TempData[result.Ok ? "SuccessMessage" : "ErrorMessage"] = result.Mensaje;
        return RedirectToAction(nameof(MapaEstaciones));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PausarRentaJson([FromForm] int id_renta)
    {
        var result = await EjecutarPausaRentaAsync(id_renta);
        if (!result.Ok)
        {
            return BadRequest(new { ok = false, message = result.Mensaje });
        }
        return Json(new
        {
            ok = true,
            message = result.Mensaje,
            estatus = result.Estatus,
            segundosRestantes = result.SegundosRestantes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExtenderRenta(int id_renta, int? id_tarifa_extra)
    {
        var result = await EjecutarExtensionRentaAsync(id_renta, id_tarifa_extra);
        TempData[result.Ok ? "SuccessMessage" : "ErrorMessage"] = result.Mensaje;
        return RedirectToAction(nameof(MapaEstaciones));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExtenderRentaJson([FromForm] int id_renta, [FromForm] int? id_tarifa_extra)
    {
        var result = await EjecutarExtensionRentaAsync(id_renta, id_tarifa_extra);
        if (!result.Ok)
        {
            return BadRequest(new { ok = false, message = result.Mensaje });
        }
        return Json(new
        {
            ok = true,
            message = result.Mensaje,
            minutosContratados = result.MinutosContratados,
            montoTiempo = result.MontoTiempo,
            segundosRestantes = result.SegundosRestantes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizarRenta(int id_renta, bool irAPos = true)
    {
        var result = await EjecutarFinalizarRentaAsync(id_renta);
        if (!result.Ok)
        {
            TempData["ErrorMessage"] = result.Mensaje;
            return RedirectToAction(nameof(MapaEstaciones));
        }

        if (irAPos)
        {
            TempData["SuccessMessage"] = $"Renta {result.Folio} finalizada. Lista para liquidación en Punto de Venta.";
            return RedirectToAction("PuntoVenta", "Pos", new { idRenta = id_renta });
        }

        TempData["SuccessMessage"] = result.Mensaje;
        return RedirectToAction(nameof(MapaEstaciones));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FinalizarRentaJson([FromForm] int id_renta)
    {
        var result = await EjecutarFinalizarRentaAsync(id_renta);
        if (!result.Ok)
        {
            return BadRequest(new { ok = false, message = result.Mensaje });
        }
        return Json(new { ok = true, message = result.Mensaje });
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View("~/Views/Shared/Error.cshtml");
    }

    private async Task<(bool Ok, string Mensaje, int Estatus, int SegundosRestantes)> EjecutarPausaRentaAsync(int id_renta)
    {
        var renta = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .FirstOrDefaultAsync(r => r.id_renta == id_renta);

        if (renta == null || (renta.id_estatus_renta != 1 && renta.id_estatus_renta != 2))
        {
            return (false, "No se encontró una sesión activa o pausada.", 0, 0);
        }

        string mensaje;
        if (renta.id_estatus_renta == 1)
        {
            renta.id_estatus_renta = 2; // Pausada
            var transcurrido = (int)Math.Max(0, Math.Round((DateTime.UtcNow - renta.fecha_hora_inicio).TotalMinutes));
            renta.minutos_consumidos = Math.Min(renta.minutos_contratados, transcurrido);
            mensaje = $"Sesión {renta.folio_renta} ({renta.Equipo?.codigo_equipo}) pausada.";
        }
        else
        {
            renta.id_estatus_renta = 1; // Reanudar Activa
            renta.fecha_hora_inicio = DateTime.UtcNow.AddMinutes(-renta.minutos_consumidos);
            mensaje = $"Sesión {renta.folio_renta} ({renta.Equipo?.codigo_equipo}) reanudada.";
        }

        _context.tbl_rentas_tiempo.Update(renta);
        await _context.SaveChangesAsync();

        int segundosRestantes = renta.id_estatus_renta == 2
            ? Math.Max(0, (renta.minutos_contratados - renta.minutos_consumidos) * 60)
            : (int)Math.Max(0, (renta.fecha_hora_inicio.AddMinutes(renta.minutos_contratados) - DateTime.UtcNow).TotalSeconds);

        return (true, mensaje, renta.id_estatus_renta, segundosRestantes);
    }

    private async Task<(bool Ok, string Mensaje, int MinutosContratados, decimal MontoTiempo, int SegundosRestantes)> EjecutarExtensionRentaAsync(int id_renta, int? id_tarifa_extra)
    {
        var renta = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .FirstOrDefaultAsync(r => r.id_renta == id_renta);

        if (renta == null || (renta.id_estatus_renta != 1 && renta.id_estatus_renta != 2))
        {
            return (false, "No se encontró la sesión de renta activa.", 0, 0m, 0);
        }

        tbl_tarifas_tiempo? tarifaExtra = null;
        if (id_tarifa_extra.HasValue)
        {
            tarifaExtra = await _context.tbl_tarifas_tiempo.FindAsync(id_tarifa_extra.Value);
        }
        tarifaExtra ??= await _context.tbl_tarifas_tiempo
            .Where(t => t.es_activo)
            .OrderBy(t => t.minutos_duracion)
            .FirstOrDefaultAsync();

        int minExtra = tarifaExtra?.minutos_duracion ?? 30;
        decimal precioExtra = tarifaExtra?.precio ?? 20.00m;

        renta.minutos_contratados += minExtra;
        renta.monto_tiempo += precioExtra;

        _context.tbl_rentas_tiempo.Update(renta);
        await _context.SaveChangesAsync();

        int segundosRestantes = renta.id_estatus_renta == 2
            ? Math.Max(0, (renta.minutos_contratados - renta.minutos_consumidos) * 60)
            : (int)Math.Max(0, (renta.fecha_hora_inicio.AddMinutes(renta.minutos_contratados) - DateTime.UtcNow).TotalSeconds);

        string msg = $"Se agregaron +{minExtra} min (+${precioExtra:F2} MXN) a {renta.Equipo?.codigo_equipo}.";
        return (true, msg, renta.minutos_contratados, renta.monto_tiempo, segundosRestantes);
    }

    private async Task<(bool Ok, string Mensaje, string Folio)> EjecutarFinalizarRentaAsync(int id_renta)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        var renta = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .FirstOrDefaultAsync(r => r.id_renta == id_renta);

        if (renta == null || (renta.id_estatus_renta != 1 && renta.id_estatus_renta != 2))
        {
            return (false, "La sesión de renta no existe o ya fue finalizada.", "");
        }

        var ahora = DateTime.UtcNow;
        var minutosReales = renta.id_estatus_renta == 2
            ? renta.minutos_consumidos
            : (int)Math.Max(1, Math.Round((ahora - renta.fecha_hora_inicio).TotalMinutes));

        renta.fecha_hora_fin = ahora;
        renta.minutos_consumidos = Math.Max(renta.minutos_consumidos, Math.Min(renta.minutos_contratados, minutosReales));
        renta.id_estatus_renta = 3; // Finalizada con Éxito
        _context.tbl_rentas_tiempo.Update(renta);

        if (renta.Equipo != null)
        {
            var estatusDisponible = await _context.tbl_cat_estatus_equipo
                .FirstOrDefaultAsync(s => s.nombre_estatus == "Disponible");
            renta.Equipo.id_estatus_equipo = estatusDisponible?.id_estatus_equipo ?? 1;
            _context.tbl_equipos.Update(renta.Equipo);
        }

        if (renta.Cliente != null)
        {
            decimal horasSesion = Math.Round(renta.minutos_contratados / 60.0m, 2);
            renta.Cliente.horas_totales_jugadas += horasSesion;
            renta.Cliente.puntos_lealtad += (int)Math.Round(renta.monto_tiempo / 2.5m);
            _context.tbl_clientes.Update(renta.Cliente);
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return (true, $"Renta {renta.folio_renta} finalizada y estación {renta.Equipo?.codigo_equipo} liberada.", renta.folio_renta);
    }

    private int ObtenerIdUsuarioActual()
    {
        var claim = User.FindFirst("id_usuario")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out int id) && id > 0 ? id : 1;
    }
}
