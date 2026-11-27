using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class PermisosController : Controller
{
    private readonly MaomaoDbContext _context;

    public PermisosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_permisos.OrderBy(x => x.id_permiso).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_permisos
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_permiso == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_permisos());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("clave_permiso,modulo,descripcion")] tbl_permisos item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Permiso del sistema registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_permisos.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_permiso,clave_permiso,modulo,descripcion")] tbl_permisos item)
    {
        if (id != item.id_permiso) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_permisos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.clave_permiso = item.clave_permiso;
        existing.modulo = item.modulo;
        existing.descripcion = item.descripcion;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Permiso actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_permisos.FirstOrDefaultAsync(m => m.id_permiso == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_permisos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_permisos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Permiso dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
