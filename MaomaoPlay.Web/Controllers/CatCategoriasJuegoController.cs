using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class CatCategoriasJuegoController : Controller
{
    private readonly MaomaoDbContext _context;

    public CatCategoriasJuegoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_cat_categorias_juego.OrderBy(x => x.id_categoria_juego).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_categorias_juego
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_categoria_juego == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_cat_categorias_juego());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_categoria,descripcion")] tbl_cat_categorias_juego item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Categoría de videojuego registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_categorias_juego.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_categoria_juego,nombre_categoria,descripcion")] tbl_cat_categorias_juego item)
    {
        if (id != item.id_categoria_juego) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_cat_categorias_juego.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_categoria = item.nombre_categoria;
        existing.descripcion = item.descripcion;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Categoría de videojuego actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_categorias_juego.FirstOrDefaultAsync(m => m.id_categoria_juego == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_cat_categorias_juego.FindAsync(id);
        if (item != null)
        {
            _context.tbl_cat_categorias_juego.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Categoría de videojuego dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
