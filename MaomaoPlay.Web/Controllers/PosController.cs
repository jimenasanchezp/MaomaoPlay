using System.Security.Claims;
using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class PosController : Controller
{
    private readonly MaomaoDbContext _context;

    public PosController(MaomaoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> PuntoVenta(int? idRenta = null, int? idEquipo = null, int? idCliente = null, string? q = null)
    {
        var productosQuery = _context.tbl_productos
            .AsNoTracking()
            .Where(p => p.es_activo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            productosQuery = productosQuery.Where(p =>
                p.nombre_producto.ToLower().Contains(term) ||
                p.codigo_barras.ToLower().Contains(term));
        }

        var productos = await productosQuery
            .OrderBy(p => p.nombre_producto)
            .ToListAsync();

        var rentasPendientes = await _context.tbl_rentas_tiempo
            .AsNoTracking()
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .Include(r => r.Tarifa)
            .Where(r => !_context.tbl_ventas.Any(v => v.id_renta == r.id_renta) &&
                        (r.id_estatus_renta == 1 || r.id_estatus_renta == 2 || r.id_estatus_renta == 3))
            .OrderByDescending(r => r.fecha_hora_inicio)
            .ToListAsync();

        tbl_rentas_tiempo? rentaSeleccionada = null;
        if (idRenta.HasValue)
        {
            rentaSeleccionada = rentasPendientes.FirstOrDefault(r => r.id_renta == idRenta.Value);
        }
        else if (idEquipo.HasValue)
        {
            rentaSeleccionada = rentasPendientes.FirstOrDefault(r => r.id_equipo == idEquipo.Value);
        }
        else
        {
            rentaSeleccionada = rentasPendientes.FirstOrDefault(r => r.id_estatus_renta == 1);
        }

        var clientes = await _context.tbl_clientes
            .AsNoTracking()
            .OrderBy(c => c.gamertag)
            .ToListAsync();

        var metodosPago = await _context.tbl_cat_metodos_pago
            .AsNoTracking()
            .OrderBy(m => m.id_metodo_pago)
            .ToListAsync();

        var danosPendientes = await _context.tbl_reportes_danos
            .AsNoTracking()
            .Include(d => d.Equipo)
            .Include(d => d.Cliente)
            .Where(d => !d.es_pagado && d.monto_cobrado > 0)
            .OrderByDescending(d => d.fecha_reporte)
            .ToListAsync();

        int maxVentaId = await _context.tbl_ventas.IgnoreQueryFilters().MaxAsync(v => (int?)v.id_venta) ?? 0;
        ViewBag.FolioSugerido = $"VTA-{DateTime.UtcNow.Year}-{maxVentaId + 1:D4}";
        ViewBag.RentaSeleccionada = rentaSeleccionada;
        ViewBag.RentasPendientes = rentasPendientes;
        ViewBag.Clientes = clientes;
        ViewBag.ClienteSeleccionadoId = idCliente ?? rentaSeleccionada?.id_cliente ?? clientes.FirstOrDefault()?.id_cliente ?? 1;
        ViewBag.MetodosPago = metodosPago;
        ViewBag.DanosPendientes = danosPendientes;
        ViewBag.Busqueda = q;

        return View(productos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcesarVenta(
        int id_cliente,
        int? id_renta,
        int? id_reporte_dano,
        int id_metodo_pago,
        decimal total_descuento,
        decimal monto_recibido,
        string? numero_operacion_voucher,
        int[]? productoIds,
        int[]? cantidades,
        bool cerrar_renta = false)
    {
        var resultado = await EjecutarVentaAtomicaAsync(
            id_cliente,
            id_renta,
            id_reporte_dano,
            id_metodo_pago,
            total_descuento,
            monto_recibido,
            numero_operacion_voucher,
            productoIds,
            cantidades,
            cerrar_renta);

        if (!resultado.Ok)
        {
            TempData["ErrorMessage"] = resultado.Mensaje;
            return RedirectToAction(nameof(PuntoVenta), new { idRenta = id_renta, idCliente = id_cliente });
        }

        TempData["SuccessMessage"] = resultado.Mensaje;
        return RedirectToAction(nameof(PuntoVenta));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcesarVentaJson(
        [FromForm] int id_cliente,
        [FromForm] int? id_renta,
        [FromForm] int? id_reporte_dano,
        [FromForm] int id_metodo_pago,
        [FromForm] decimal total_descuento,
        [FromForm] decimal monto_recibido,
        [FromForm] string? numero_operacion_voucher,
        [FromForm] int[]? productoIds,
        [FromForm] int[]? cantidades,
        [FromForm] bool cerrar_renta = true)
    {
        try
        {
            var resultado = await EjecutarVentaAtomicaAsync(
                id_cliente,
                id_renta,
                id_reporte_dano,
                id_metodo_pago,
                total_descuento,
                monto_recibido,
                numero_operacion_voucher,
                productoIds,
                cantidades,
                cerrar_renta);

            if (!resultado.Ok)
            {
                return BadRequest(new { ok = false, message = resultado.Mensaje });
            }

            return Json(new
            {
                ok = true,
                message = resultado.Mensaje,
                folio = resultado.Folio,
                totalNeto = resultado.TotalNeto,
                cambio = resultado.Cambio
            });
        }
        catch (Exception ex)
        {
            var detalle = ex.InnerException?.Message ?? ex.Message;
            return StatusCode(500, new { ok = false, message = $"Error al registrar la venta: {detalle}" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> CorteTurno()
    {
        var fechaUltimoCierre = await ObtenerFechaUltimoCierreCajaAsync();

        var ventasQuery = _context.tbl_ventas
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.UsuarioCajero)
            .Include(v => v.Renta)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Producto)
            .Include(v => v.Pagos)
                .ThenInclude(p => p.MetodoPago)
            .AsQueryable();

        if (fechaUltimoCierre.HasValue)
        {
            ventasQuery = ventasQuery.Where(v => v.fecha_venta > fechaUltimoCierre.Value);
        }

        var ventas = await ventasQuery
            .OrderByDescending(v => v.fecha_venta)
            .ToListAsync();

        ViewBag.FechaUltimoCierre = fechaUltimoCierre;
        return View(ventas);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarCorteTurno(string? observaciones)
    {
        int idUsuario = ObtenerIdUsuarioActual();
        var fechaUltimoCierre = await ObtenerFechaUltimoCierreCajaAsync();

        var ventasTurnoQuery = _context.tbl_ventas.AsQueryable();
        if (fechaUltimoCierre.HasValue)
        {
            ventasTurnoQuery = ventasTurnoQuery.Where(v => v.fecha_venta > fechaUltimoCierre.Value);
        }

        var totalTurno = await ventasTurnoQuery.SumAsync(v => (decimal?)v.total_neto) ?? 0m;

        var bitacora = new tbl_bitacora_accesos
        {
            id_usuario = idUsuario,
            direccion_ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1",
            tipo_evento = "CIERRE_CAJA",
            fecha_hora = DateTime.UtcNow,
            detalles = $"Corte de turno conciliado por ${totalTurno:F2} MXN. {observaciones}".Trim()
        };

        if (bitacora.detalles.Length > 250)
        {
            bitacora.detalles = bitacora.detalles[..250];
        }

        _context.tbl_bitacora_accesos.Add(bitacora);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Corte de turno registrado en Bitácora de Auditoría (CIERRE_CAJA) por un acumulado de ${totalTurno:F2} MXN.";
        return RedirectToAction(nameof(CorteTurno));
    }

    private async Task<(bool Ok, string Mensaje, string Folio, decimal TotalNeto, decimal Cambio)> EjecutarVentaAtomicaAsync(
        int id_cliente,
        int? id_renta,
        int? id_reporte_dano,
        int id_metodo_pago,
        decimal total_descuento,
        decimal monto_recibido,
        string? numero_operacion_voucher,
        int[]? productoIds,
        int[]? cantidades,
        bool cerrar_renta)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        int idUsuarioCajero = ObtenerIdUsuarioActual();

        decimal subtotalTiempo = 0m;
        tbl_rentas_tiempo? renta = null;
        if (id_renta.HasValue && id_renta.Value > 0)
        {
            bool rentaYaLiquidada = await _context.tbl_ventas.AnyAsync(v => v.id_renta == id_renta.Value);
            if (rentaYaLiquidada)
            {
                return (false, "Esta sesión de renta ya fue liquidada anteriormente (protección anti-doble cobro).", "", 0m, 0m);
            }

            renta = await _context.tbl_rentas_tiempo
                .Include(r => r.Equipo)
                .Include(r => r.Cliente)
                .FirstOrDefaultAsync(r => r.id_renta == id_renta.Value);

            if (renta == null)
            {
                return (false, "No se encontró la renta vinculada.", "", 0m, 0m);
            }

            subtotalTiempo = renta.monto_tiempo;
            id_cliente = renta.id_cliente;
        }

        decimal cargoDano = 0m;
        tbl_reportes_danos? reporteDano = null;
        if (id_reporte_dano.HasValue && id_reporte_dano.Value > 0)
        {
            reporteDano = await _context.tbl_reportes_danos.FindAsync(id_reporte_dano.Value);
            if (reporteDano == null)
            {
                return (false, "El reporte de daño seleccionado no existe.", "", 0m, 0m);
            }
            if (reporteDano.es_pagado)
            {
                return (false, "El cargo por daño seleccionado ya fue pagado anteriormente (protección anti-doble cobro).", "", 0m, 0m);
            }
            cargoDano = reporteDano.monto_cobrado;
        }

        var lineasDetalle = new List<(tbl_productos Producto, int Cantidad, decimal Subtotal)>();
        if (productoIds != null && cantidades != null)
        {
            var agrupados = new Dictionary<int, int>();
            for (int i = 0; i < Math.Min(productoIds.Length, cantidades.Length); i++)
            {
                int prodId = productoIds[i];
                int cant = cantidades[i];
                if (prodId <= 0 || cant <= 0) continue;
                agrupados[prodId] = agrupados.TryGetValue(prodId, out int prev) ? prev + cant : cant;
            }

            foreach (var kv in agrupados)
            {
                var prod = await _context.tbl_productos.FindAsync(kv.Key);
                if (prod == null || !prod.es_activo)
                {
                    return (false, "Uno de los productos seleccionados ya no está disponible.", "", 0m, 0m);
                }
                if (prod.stock_actual < kv.Value)
                {
                    return (false, $"Stock insuficiente para '{prod.nombre_producto}'. Disponible: {prod.stock_actual}, solicitado: {kv.Value}.", "", 0m, 0m);
                }

                lineasDetalle.Add((prod, kv.Value, prod.precio_venta * kv.Value));
            }
        }

        decimal subtotalProductos = lineasDetalle.Sum(x => x.Subtotal);
        decimal subtotalGeneral = subtotalTiempo + subtotalProductos + cargoDano;

        if (subtotalGeneral <= 0)
        {
            return (false, "El ticket no tiene conceptos por cobrar (agrega productos o vincula una renta activa).", "", 0m, 0m);
        }

        total_descuento = Math.Max(0m, Math.Min(subtotalGeneral, total_descuento));
        decimal totalNeto = Math.Max(0m, subtotalGeneral - total_descuento);

        var metodoPago = await _context.tbl_cat_metodos_pago.FindAsync(id_metodo_pago)
                         ?? await _context.tbl_cat_metodos_pago.OrderBy(m => m.id_metodo_pago).FirstAsync();

        // Validación estricta de pago: en efectivo nunca igualar silenciosamente si falta dinero
        if (metodoPago.id_metodo_pago == 1)
        {
            if (monto_recibido < totalNeto)
            {
                decimal faltante = totalNeto - monto_recibido;
                return (false, $"Monto insuficiente en efectivo: faltan ${faltante:F2} MXN para cubrir el total neto.", "", totalNeto, 0m);
            }
        }
        else
        {
            if (monto_recibido <= 0)
            {
                monto_recibido = totalNeto;
            }
            else if (monto_recibido < totalNeto)
            {
                decimal faltante = totalNeto - monto_recibido;
                return (false, $"El monto capturado es menor al total neto (faltan ${faltante:F2} MXN).", "", totalNeto, 0m);
            }
        }

        decimal cambio = Math.Max(0m, monto_recibido - totalNeto);

        int maxVentaId = await _context.tbl_ventas.IgnoreQueryFilters().MaxAsync(v => (int?)v.id_venta) ?? 0;
        string folioVenta = $"VTA-{DateTime.UtcNow.Year}-{maxVentaId + 1:D4}";

        var venta = new tbl_ventas
        {
            folio_venta = folioVenta,
            id_cliente = id_cliente,
            id_usuario_cajero = idUsuarioCajero,
            id_renta = renta?.id_renta,
            subtotal = subtotalGeneral,
            total_descuento = total_descuento,
            total_neto = totalNeto,
            fecha_venta = DateTime.UtcNow
        };

        // Si se liquida desde el panel unificado y la renta seguía activa/pausada, cerrarla atómicamente
        if (cerrar_renta && renta != null && (renta.id_estatus_renta == 1 || renta.id_estatus_renta == 2))
        {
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
        }

        // Guardar cabecera primero dentro de la transacción para obtener id_venta generado
        _context.tbl_ventas.Add(venta);
        await _context.SaveChangesAsync();

        foreach (var item in lineasDetalle)
        {
            var detalle = new tbl_detalle_venta
            {
                id_venta = venta.id_venta,
                id_producto = item.Producto.id_producto,
                cantidad = item.Cantidad,
                precio_unitario = item.Producto.precio_venta,
                subtotal_linea = item.Subtotal
            };
            _context.tbl_detalle_venta.Add(detalle);

            item.Producto.stock_actual -= item.Cantidad;
            _context.tbl_productos.Update(item.Producto);
        }

        var pago = new tbl_pagos
        {
            id_venta = venta.id_venta,
            id_metodo_pago = metodoPago.id_metodo_pago,
            monto_pagado = monto_recibido,
            cambio_entregado = cambio,
            numero_operacion_voucher = string.IsNullOrWhiteSpace(numero_operacion_voucher) ? null : numero_operacion_voucher.Trim(),
            fecha_pago = DateTime.UtcNow
        };
        _context.tbl_pagos.Add(pago);

        if (reporteDano != null)
        {
            reporteDano.es_pagado = true;
            _context.tbl_reportes_danos.Update(reporteDano);
        }

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        string msg = $"Ticket {folioVenta} cobrado con éxito. Total Neto: ${totalNeto:F2} MXN · Recibido: ${monto_recibido:F2} MXN · Cambio: ${cambio:F2} MXN.";
        return (true, msg, folioVenta, totalNeto, cambio);
    }

    private async Task<DateTime?> ObtenerFechaUltimoCierreCajaAsync()
    {
        return await _context.tbl_bitacora_accesos
            .AsNoTracking()
            .Where(b => b.tipo_evento == "CIERRE_CAJA")
            .OrderByDescending(b => b.fecha_hora)
            .Select(b => (DateTime?)b.fecha_hora)
            .FirstOrDefaultAsync();
    }

    private int ObtenerIdUsuarioActual()
    {
        var claim = User.FindFirst("id_usuario")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out int id) && id > 0 ? id : 1;
    }
}
