using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class RolesController : Controller
{
    private readonly MaomaoDbContext _context;

    public RolesController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_roles.OrderBy(x => x.id_rol).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_roles
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_rol == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_roles());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_rol,descripcion")] tbl_roles item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Rol RBAC creado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_roles.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_rol,nombre_rol,descripcion")] tbl_roles item)
    {
        if (id != item.id_rol) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_roles.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_rol = item.nombre_rol;
        existing.descripcion = item.descripcion;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Rol RBAC actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_roles.FirstOrDefaultAsync(m => m.id_rol == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_roles.FindAsync(id);
        if (item != null)
        {
            _context.tbl_roles.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Rol RBAC dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
