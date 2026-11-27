using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class ProductosController : Controller
{
    private readonly MaomaoDbContext _context;

    public ProductosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_productos.OrderBy(x => x.id_producto).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_productos
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_producto == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_productos { stock_actual = 20, stock_minimo = 5, es_activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("codigo_barras,nombre_producto,precio_venta,costo_unitario,stock_actual,stock_minimo,es_activo")] tbl_productos item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Producto de cafetería registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_productos.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_producto,codigo_barras,nombre_producto,precio_venta,costo_unitario,stock_actual,stock_minimo,es_activo")] tbl_productos item)
    {
        if (id != item.id_producto) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_productos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.codigo_barras = item.codigo_barras;
        existing.nombre_producto = item.nombre_producto;
        existing.precio_venta = item.precio_venta;
        existing.costo_unitario = item.costo_unitario;
        existing.stock_actual = item.stock_actual;
        existing.stock_minimo = item.stock_minimo;
        existing.es_activo = item.es_activo;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Producto actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_productos.FirstOrDefaultAsync(m => m.id_producto == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_productos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_productos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Producto dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
