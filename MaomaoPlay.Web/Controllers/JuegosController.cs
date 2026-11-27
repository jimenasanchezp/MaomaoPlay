using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class JuegosController : Controller
{
    private readonly MaomaoDbContext _context;

    public JuegosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_juegos
            .Include(j => j.CategoriaJuego)
            .OrderBy(j => j.titulo)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_juegos
            .Include(j => j.CategoriaJuego)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_juego == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Categorias = new SelectList(await _context.tbl_cat_categorias_juego.OrderBy(c => c.nombre_categoria).ToListAsync(), "id_categoria_juego", "nombre_categoria");
        return View(new tbl_juegos { clasificacion_edad = "T", max_jugadores = 4, es_activo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("titulo,id_categoria_juego,clasificacion_edad,max_jugadores,desarrollador,es_activo")] tbl_juegos item)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = new SelectList(await _context.tbl_cat_categorias_juego.OrderBy(c => c.nombre_categoria).ToListAsync(), "id_categoria_juego", "nombre_categoria", item.id_categoria_juego);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Videojuego registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_juegos.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Categorias = new SelectList(await _context.tbl_cat_categorias_juego.OrderBy(c => c.nombre_categoria).ToListAsync(), "id_categoria_juego", "nombre_categoria", item.id_categoria_juego);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_juego,titulo,id_categoria_juego,clasificacion_edad,max_jugadores,desarrollador,es_activo")] tbl_juegos item)
    {
        if (id != item.id_juego) return NotFound();
        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = new SelectList(await _context.tbl_cat_categorias_juego.OrderBy(c => c.nombre_categoria).ToListAsync(), "id_categoria_juego", "nombre_categoria", item.id_categoria_juego);
            return View(item);
        }

        var existing = await _context.tbl_juegos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.titulo = item.titulo;
        existing.id_categoria_juego = item.id_categoria_juego;
        existing.clasificacion_edad = item.clasificacion_edad;
        existing.max_jugadores = item.max_jugadores;
        existing.desarrollador = item.desarrollador;
        existing.es_activo = item.es_activo;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Videojuego actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_juegos
            .Include(j => j.CategoriaJuego)
            .FirstOrDefaultAsync(m => m.id_juego == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_juegos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_juegos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Videojuego dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
