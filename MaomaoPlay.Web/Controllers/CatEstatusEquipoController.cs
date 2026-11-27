using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class CatEstatusEquipoController : Controller
{
    private readonly MaomaoDbContext _context;

    public CatEstatusEquipoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_cat_estatus_equipo.OrderBy(x => x.id_estatus_equipo).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_equipo
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_estatus_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_cat_estatus_equipo { permite_renta = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_estatus,permite_renta")] tbl_cat_estatus_equipo item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estatus de equipo creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_equipo.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_estatus_equipo,nombre_estatus,permite_renta")] tbl_cat_estatus_equipo item)
    {
        if (id != item.id_estatus_equipo) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_cat_estatus_equipo.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_estatus = item.nombre_estatus;
        existing.permite_renta = item.permite_renta;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estatus de equipo actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_equipo.FirstOrDefaultAsync(m => m.id_estatus_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_cat_estatus_equipo.FindAsync(id);
        if (item != null)
        {
            _context.tbl_cat_estatus_equipo.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Estatus de equipo dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
