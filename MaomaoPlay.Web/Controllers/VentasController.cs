using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class VentasController : Controller
{
    private readonly MaomaoDbContext _context;

    public VentasController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_ventas
            .Include(v => v.Cliente)
            .Include(v => v.UsuarioCajero)
            .Include(v => v.Renta)
            .OrderByDescending(v => v.id_venta)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_ventas
            .Include(v => v.Cliente)
            .Include(v => v.UsuarioCajero)
            .Include(v => v.Renta)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_venta == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        int count = await _context.tbl_ventas.IgnoreQueryFilters().CountAsync();
        return View(new tbl_ventas
        {
            folio_venta = $"VTA-{DateTime.UtcNow.Year}-{count + 1:D4}",
            fecha_venta = DateTime.UtcNow
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("folio_venta,id_cliente,id_usuario_cajero,id_renta,subtotal,total_descuento,total_neto,fecha_venta")] tbl_ventas item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Venta registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_ventas.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_venta,folio_venta,id_cliente,id_usuario_cajero,id_renta,subtotal,total_descuento,total_neto,fecha_venta")] tbl_ventas item)
    {
        if (id != item.id_venta) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_ventas.FindAsync(id);
        if (existing == null) return NotFound();

        existing.folio_venta = item.folio_venta;
        existing.id_cliente = item.id_cliente;
        existing.id_usuario_cajero = item.id_usuario_cajero;
        existing.id_renta = item.id_renta;
        existing.subtotal = item.subtotal;
        existing.total_descuento = item.total_descuento;
        existing.total_neto = item.total_neto;
        existing.fecha_venta = item.fecha_venta;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Venta actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_ventas
            .Include(v => v.Cliente)
            .Include(v => v.UsuarioCajero)
            .FirstOrDefaultAsync(m => m.id_venta == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_ventas.FindAsync(id);
        if (item != null)
        {
            _context.tbl_ventas.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Venta dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_ventas? item = null)
    {
        ViewBag.Clientes = new SelectList(await _context.tbl_clientes.OrderBy(c => c.gamertag).ToListAsync(), "id_cliente", "gamertag", item?.id_cliente);
        ViewBag.Cajeros = new SelectList(await _context.tbl_usuarios_empleados.OrderBy(u => u.nombre_completo).ToListAsync(), "id_usuario", "nombre_completo", item?.id_usuario_cajero);
        ViewBag.Rentas = new SelectList(await _context.tbl_rentas_tiempo.OrderByDescending(r => r.id_renta).ToListAsync(), "id_renta", "folio_renta", item?.id_renta);
    }
}
