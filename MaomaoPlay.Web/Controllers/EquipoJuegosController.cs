using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class EquipoJuegosController : Controller
{
    private readonly MaomaoDbContext _context;

    public EquipoJuegosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_equipo_juegos
            .Include(ej => ej.Equipo)
            .Include(ej => ej.Juego)
            .OrderBy(ej => ej.id_equipo).ThenBy(ej => ej.id_juego)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id_equipo, int? id_juego)
    {
        if (id_equipo == null || id_juego == null) return NotFound();
        var item = await _context.tbl_equipo_juegos
            .Include(ej => ej.Equipo)
            .Include(ej => ej.Juego)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_equipo == id_equipo && m.id_juego == id_juego);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_equipo_juegos { fecha_instalacion = DateTime.UtcNow.Date, version_instalada = "v1.0" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_equipo,id_juego,fecha_instalacion,version_instalada")] tbl_equipo_juegos item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item.id_equipo, item.id_juego);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Instalación de videojuego registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id_equipo, int? id_juego)
    {
        if (id_equipo == null || id_juego == null) return NotFound();
        var item = await _context.tbl_equipo_juegos
            .FirstOrDefaultAsync(m => m.id_equipo == id_equipo && m.id_juego == id_juego);
        if (item == null) return NotFound();
        await CargarCombosAsync(item.id_equipo, item.id_juego);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id_equipo, int id_juego, [Bind("id_equipo,id_juego,fecha_instalacion,version_instalada")] tbl_equipo_juegos item)
    {
        var existing = await _context.tbl_equipo_juegos
            .FirstOrDefaultAsync(m => m.id_equipo == id_equipo && m.id_juego == id_juego);
        if (existing == null) return NotFound();

        existing.fecha_instalacion = item.fecha_instalacion;
        existing.version_instalada = item.version_instalada;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Instalación actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id_equipo, int? id_juego)
    {
        if (id_equipo == null || id_juego == null) return NotFound();
        var item = await _context.tbl_equipo_juegos
            .Include(ej => ej.Equipo)
            .Include(ej => ej.Juego)
            .FirstOrDefaultAsync(m => m.id_equipo == id_equipo && m.id_juego == id_juego);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id_equipo, int id_juego)
    {
        var item = await _context.tbl_equipo_juegos
            .FirstOrDefaultAsync(m => m.id_equipo == id_equipo && m.id_juego == id_juego);
        if (item != null)
        {
            _context.tbl_equipo_juegos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Instalación dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(int? idEquipo = null, int? idJuego = null)
    {
        ViewBag.Equipos = new SelectList(await _context.tbl_equipos.OrderBy(e => e.codigo_equipo).ToListAsync(), "id_equipo", "codigo_equipo", idEquipo);
        ViewBag.Juegos = new SelectList(await _context.tbl_juegos.OrderBy(j => j.titulo).ToListAsync(), "id_juego", "titulo", idJuego);
    }
}
