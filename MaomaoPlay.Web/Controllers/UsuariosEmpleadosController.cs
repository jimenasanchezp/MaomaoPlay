using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class UsuariosEmpleadosController : Controller
{
    private readonly MaomaoDbContext _context;
    private readonly ServicioCriptografico _cripto;

    public UsuariosEmpleadosController(MaomaoDbContext context, ServicioCriptografico cripto)
    {
        _context = context;
        _cripto = cripto;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_usuarios_empleados
            .Include(u => u.Rol)
            .OrderBy(u => u.id_usuario)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_usuarios_empleados
            .Include(u => u.Rol)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_usuario == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = new SelectList(await _context.tbl_roles.OrderBy(r => r.id_rol).ToListAsync(), "id_rol", "nombre_rol");
        return View(new tbl_usuarios_empleados { es_activo = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("id_rol,nombre_usuario,nombre_completo,correo_institucional,es_activo")] tbl_usuarios_empleados item,
        string? password_plano)
    {
        ModelState.Remove(nameof(item.password_hash));
        ModelState.Remove(nameof(item.password_salt));

        if (string.IsNullOrWhiteSpace(password_plano) || password_plano.Length < 6)
        {
            ModelState.AddModelError("password_plano", "La contraseña debe tener al menos 6 caracteres para ser hasheada con BCrypt.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(await _context.tbl_roles.OrderBy(r => r.id_rol).ToListAsync(), "id_rol", "nombre_rol", item.id_rol);
            return View(item);
        }

        var (hash, salt) = _cripto.GenerarHashBcrypt(password_plano!);
        item.password_hash = hash;
        item.password_salt = salt;

        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Empleado '{item.nombre_usuario}' registrado con hash BCrypt + Salt.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_usuarios_empleados.FindAsync(id);
        if (item == null) return NotFound();
        ViewBag.Roles = new SelectList(await _context.tbl_roles.OrderBy(r => r.id_rol).ToListAsync(), "id_rol", "nombre_rol", item.id_rol);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("id_usuario,id_rol,nombre_usuario,nombre_completo,correo_institucional,es_activo")] tbl_usuarios_empleados item,
        string? password_plano)
    {
        if (id != item.id_usuario) return NotFound();
        ModelState.Remove(nameof(item.password_hash));
        ModelState.Remove(nameof(item.password_salt));

        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(await _context.tbl_roles.OrderBy(r => r.id_rol).ToListAsync(), "id_rol", "nombre_rol", item.id_rol);
            return View(item);
        }

        var existing = await _context.tbl_usuarios_empleados.FindAsync(id);
        if (existing == null) return NotFound();

        existing.id_rol = item.id_rol;
        existing.nombre_usuario = item.nombre_usuario;
        existing.nombre_completo = item.nombre_completo;
        existing.correo_institucional = item.correo_institucional;
        existing.es_activo = item.es_activo;

        if (!string.IsNullOrWhiteSpace(password_plano))
        {
            var (hash, salt) = _cripto.GenerarHashBcrypt(password_plano);
            existing.password_hash = hash;
            existing.password_salt = salt;
        }

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Cuenta de '{existing.nombre_usuario}' actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_usuarios_empleados
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(m => m.id_usuario == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_usuarios_empleados.FindAsync(id);
        if (item != null)
        {
            _context.tbl_usuarios_empleados.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Empleado dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
