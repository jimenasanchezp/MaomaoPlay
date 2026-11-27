using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class CatTiposEquipoController : Controller
{
    private readonly MaomaoDbContext _context;

    public CatTiposEquipoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_cat_tipos_equipo.OrderBy(x => x.id_tipo_equipo).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_tipos_equipo
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_tipo_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_cat_tipos_equipo());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_tipo,descripcion")] tbl_cat_tipos_equipo item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Tipo de equipo registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_tipos_equipo.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_tipo_equipo,nombre_tipo,descripcion")] tbl_cat_tipos_equipo item)
    {
        if (id != item.id_tipo_equipo) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_cat_tipos_equipo.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_tipo = item.nombre_tipo;
        existing.descripcion = item.descripcion;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Tipo de equipo actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_tipos_equipo.FirstOrDefaultAsync(m => m.id_tipo_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_cat_tipos_equipo.FindAsync(id);
        if (item != null)
        {
            _context.tbl_cat_tipos_equipo.Remove(item); // InterceptorAuditoria convierte en Baja Lógica
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Registro dado de baja lógicamente (eliminado = true).";
        }
        return RedirectToAction(nameof(Index));
    }
}
