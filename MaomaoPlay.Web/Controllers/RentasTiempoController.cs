using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class RentasTiempoController : Controller
{
    private readonly MaomaoDbContext _context;

    public RentasTiempoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .Include(r => r.Tarifa)
            .Include(r => r.UsuarioCajero)
            .Include(r => r.EstatusRenta)
            .OrderByDescending(r => r.id_renta)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .Include(r => r.Tarifa)
            .Include(r => r.UsuarioCajero)
            .Include(r => r.EstatusRenta)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_renta == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        int count = await _context.tbl_rentas_tiempo.IgnoreQueryFilters().CountAsync();
        return View(new tbl_rentas_tiempo
        {
            folio_renta = $"REN-{DateTime.UtcNow.Year}-{count + 1:D4}",
            fecha_hora_inicio = DateTime.UtcNow,
            minutos_contratados = 60,
            monto_tiempo = 35.00m
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("folio_renta,id_equipo,id_cliente,id_tarifa,id_usuario_cajero,id_estatus_renta,fecha_hora_inicio,fecha_hora_fin,minutos_contratados,minutos_consumidos,monto_tiempo")] tbl_rentas_tiempo item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Renta de tiempo registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_rentas_tiempo.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_renta,folio_renta,id_equipo,id_cliente,id_tarifa,id_usuario_cajero,id_estatus_renta,fecha_hora_inicio,fecha_hora_fin,minutos_contratados,minutos_consumidos,monto_tiempo")] tbl_rentas_tiempo item)
    {
        if (id != item.id_renta) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_rentas_tiempo.FindAsync(id);
        if (existing == null) return NotFound();

        existing.folio_renta = item.folio_renta;
        existing.id_equipo = item.id_equipo;
        existing.id_cliente = item.id_cliente;
        existing.id_tarifa = item.id_tarifa;
        existing.id_usuario_cajero = item.id_usuario_cajero;
        existing.id_estatus_renta = item.id_estatus_renta;
        existing.fecha_hora_inicio = item.fecha_hora_inicio;
        existing.fecha_hora_fin = item.fecha_hora_fin;
        existing.minutos_contratados = item.minutos_contratados;
        existing.minutos_consumidos = item.minutos_consumidos;
        existing.monto_tiempo = item.monto_tiempo;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Renta de tiempo actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_rentas_tiempo
            .Include(r => r.Equipo)
            .Include(r => r.Cliente)
            .FirstOrDefaultAsync(m => m.id_renta == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_rentas_tiempo.FindAsync(id);
        if (item != null)
        {
            _context.tbl_rentas_tiempo.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Renta dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_rentas_tiempo? item = null)
    {
        ViewBag.Equipos = new SelectList(await _context.tbl_equipos.OrderBy(e => e.codigo_equipo).ToListAsync(), "id_equipo", "codigo_equipo", item?.id_equipo);
        ViewBag.Clientes = new SelectList(await _context.tbl_clientes.OrderBy(c => c.gamertag).ToListAsync(), "id_cliente", "gamertag", item?.id_cliente);
        ViewBag.Tarifas = new SelectList(await _context.tbl_tarifas_tiempo.OrderBy(t => t.minutos_duracion).ToListAsync(), "id_tarifa", "nombre_tarifa", item?.id_tarifa);
        ViewBag.Cajeros = new SelectList(await _context.tbl_usuarios_empleados.OrderBy(u => u.nombre_completo).ToListAsync(), "id_usuario", "nombre_completo", item?.id_usuario_cajero);
        ViewBag.EstatusRenta = new SelectList(await _context.tbl_cat_estatus_renta.OrderBy(s => s.id_estatus_renta).ToListAsync(), "id_estatus_renta", "nombre_estatus", item?.id_estatus_renta);
    }
}
