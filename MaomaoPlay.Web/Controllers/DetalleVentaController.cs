using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class DetalleVentaController : Controller
{
    private readonly MaomaoDbContext _context;

    public DetalleVentaController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_detalle_venta
            .Include(d => d.Venta)
            .Include(d => d.Producto)
            .OrderByDescending(d => d.id_detalle_venta)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_detalle_venta
            .Include(d => d.Venta)
            .Include(d => d.Producto)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_detalle_venta == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_detalle_venta { cantidad = 1, precio_unitario = 25.00m, subtotal_linea = 25.00m });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_venta,id_producto,cantidad,precio_unitario,subtotal_linea")] tbl_detalle_venta item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Detalle de venta registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_detalle_venta.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_detalle_venta,id_venta,id_producto,cantidad,precio_unitario,subtotal_linea")] tbl_detalle_venta item)
    {
        if (id != item.id_detalle_venta) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_detalle_venta.FindAsync(id);
        if (existing == null) return NotFound();

        existing.id_venta = item.id_venta;
        existing.id_producto = item.id_producto;
        existing.cantidad = item.cantidad;
        existing.precio_unitario = item.precio_unitario;
        existing.subtotal_linea = item.subtotal_linea;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Detalle de venta actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_detalle_venta
            .Include(d => d.Venta)
            .Include(d => d.Producto)
            .FirstOrDefaultAsync(m => m.id_detalle_venta == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_detalle_venta.FindAsync(id);
        if (item != null)
        {
            _context.tbl_detalle_venta.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Detalle de venta dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_detalle_venta? item = null)
    {
        ViewBag.Ventas = new SelectList(await _context.tbl_ventas.OrderByDescending(v => v.id_venta).ToListAsync(), "id_venta", "folio_venta", item?.id_venta);
        ViewBag.Productos = new SelectList(await _context.tbl_productos.OrderBy(p => p.nombre_producto).ToListAsync(), "id_producto", "nombre_producto", item?.id_producto);
    }
}
