using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class MantenimientoController : Controller
{
    private readonly MaomaoDbContext _context;

    public MantenimientoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_mantenimiento
            .Include(m => m.Equipo)
            .Include(m => m.UsuarioTecnico)
            .OrderByDescending(m => m.id_mantenimiento)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_mantenimiento
            .Include(m => m.Equipo)
            .Include(m => m.UsuarioTecnico)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_mantenimiento == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_mantenimiento { tipo_mantenimiento = "Preventivo", fecha_ingreso = DateTime.UtcNow });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_equipo,id_usuario_tecnico,tipo_mantenimiento,descripcion_problema,acciones_realizadas,costo_reparacion,fecha_ingreso,fecha_entrega")] tbl_mantenimiento item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Orden de mantenimiento registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_mantenimiento.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_mantenimiento,id_equipo,id_usuario_tecnico,tipo_mantenimiento,descripcion_problema,acciones_realizadas,costo_reparacion,fecha_ingreso,fecha_entrega")] tbl_mantenimiento item)
    {
        if (id != item.id_mantenimiento) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_mantenimiento.FindAsync(id);
        if (existing == null) return NotFound();

        existing.id_equipo = item.id_equipo;
        existing.id_usuario_tecnico = item.id_usuario_tecnico;
        existing.tipo_mantenimiento = item.tipo_mantenimiento;
        existing.descripcion_problema = item.descripcion_problema;
        existing.acciones_realizadas = item.acciones_realizadas;
        existing.costo_reparacion = item.costo_reparacion;
        existing.fecha_ingreso = item.fecha_ingreso;
        existing.fecha_entrega = item.fecha_entrega;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Mantenimiento actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_mantenimiento
            .Include(m => m.Equipo)
            .Include(m => m.UsuarioTecnico)
            .FirstOrDefaultAsync(m => m.id_mantenimiento == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_mantenimiento.FindAsync(id);
        if (item != null)
        {
            _context.tbl_mantenimiento.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Mantenimiento dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_mantenimiento? item = null)
    {
        ViewBag.Equipos = new SelectList(await _context.tbl_equipos.OrderBy(e => e.codigo_equipo).ToListAsync(), "id_equipo", "codigo_equipo", item?.id_equipo);
        ViewBag.Tecnicos = new SelectList(await _context.tbl_usuarios_empleados.OrderBy(u => u.nombre_completo).ToListAsync(), "id_usuario", "nombre_completo", item?.id_usuario_tecnico);
    }
}
