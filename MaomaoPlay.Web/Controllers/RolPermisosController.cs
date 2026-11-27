using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class RolPermisosController : Controller
{
    private readonly MaomaoDbContext _context;

    public RolPermisosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_rol_permisos
            .Include(rp => rp.Rol)
            .Include(rp => rp.Permiso)
            .OrderBy(rp => rp.id_rol).ThenBy(rp => rp.id_permiso)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id_rol, int? id_permiso)
    {
        if (id_rol == null || id_permiso == null) return NotFound();
        var item = await _context.tbl_rol_permisos
            .Include(rp => rp.Rol)
            .Include(rp => rp.Permiso)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_rol == id_rol && m.id_permiso == id_permiso);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_rol_permisos { fecha_asignacion = DateTime.UtcNow });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_rol,id_permiso,fecha_asignacion")] tbl_rol_permisos item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item.id_rol, item.id_permiso);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Asignación Rol-Permiso creada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id_rol, int? id_permiso)
    {
        if (id_rol == null || id_permiso == null) return NotFound();
        var item = await _context.tbl_rol_permisos
            .FirstOrDefaultAsync(m => m.id_rol == id_rol && m.id_permiso == id_permiso);
        if (item == null) return NotFound();
        await CargarCombosAsync(item.id_rol, item.id_permiso);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id_rol, int id_permiso, [Bind("id_rol,id_permiso,fecha_asignacion")] tbl_rol_permisos item)
    {
        var existing = await _context.tbl_rol_permisos
            .FirstOrDefaultAsync(m => m.id_rol == id_rol && m.id_permiso == id_permiso);
        if (existing == null) return NotFound();

        existing.fecha_asignacion = item.fecha_asignacion;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Asignación Rol-Permiso actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id_rol, int? id_permiso)
    {
        if (id_rol == null || id_permiso == null) return NotFound();
        var item = await _context.tbl_rol_permisos
            .Include(rp => rp.Rol)
            .Include(rp => rp.Permiso)
            .FirstOrDefaultAsync(m => m.id_rol == id_rol && m.id_permiso == id_permiso);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id_rol, int id_permiso)
    {
        var item = await _context.tbl_rol_permisos
            .FirstOrDefaultAsync(m => m.id_rol == id_rol && m.id_permiso == id_permiso);
        if (item != null)
        {
            _context.tbl_rol_permisos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Asignación Rol-Permiso dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(int? idRol = null, int? idPermiso = null)
    {
        ViewBag.Roles = new SelectList(await _context.tbl_roles.OrderBy(r => r.nombre_rol).ToListAsync(), "id_rol", "nombre_rol", idRol);
        ViewBag.Permisos = new SelectList(await _context.tbl_permisos.OrderBy(p => p.clave_permiso).ToListAsync(), "id_permiso", "clave_permiso", idPermiso);
    }
}
