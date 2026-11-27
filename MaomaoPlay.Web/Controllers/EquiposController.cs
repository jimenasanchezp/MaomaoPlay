using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class EquiposController : Controller
{
    private readonly MaomaoDbContext _context;

    public EquiposController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_equipos
            .Include(e => e.TipoEquipo)
            .Include(e => e.EstatusEquipo)
            .OrderBy(e => e.id_equipo)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_equipos
            .Include(e => e.TipoEquipo)
            .Include(e => e.EstatusEquipo)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_equipos { fecha_adquisicion = DateTime.UtcNow.Date });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("codigo_equipo,nombre_equipo,id_tipo_equipo,id_estatus_equipo,direccion_ip,direccion_mac,especificaciones,fecha_adquisicion")] tbl_equipos item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item.id_tipo_equipo, item.id_estatus_equipo);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estación / Equipo registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_equipos.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item.id_tipo_equipo, item.id_estatus_equipo);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_equipo,codigo_equipo,nombre_equipo,id_tipo_equipo,id_estatus_equipo,direccion_ip,direccion_mac,especificaciones,fecha_adquisicion")] tbl_equipos item)
    {
        if (id != item.id_equipo) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item.id_tipo_equipo, item.id_estatus_equipo);
            return View(item);
        }

        var existing = await _context.tbl_equipos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.codigo_equipo = item.codigo_equipo;
        existing.nombre_equipo = item.nombre_equipo;
        existing.id_tipo_equipo = item.id_tipo_equipo;
        existing.id_estatus_equipo = item.id_estatus_equipo;
        existing.direccion_ip = item.direccion_ip;
        existing.direccion_mac = item.direccion_mac;
        existing.especificaciones = item.especificaciones;
        existing.fecha_adquisicion = item.fecha_adquisicion;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estación / Equipo actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_equipos
            .Include(e => e.TipoEquipo)
            .Include(e => e.EstatusEquipo)
            .FirstOrDefaultAsync(m => m.id_equipo == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_equipos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_equipos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Estación dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(int? idTipo = null, int? idEstatus = null)
    {
        ViewBag.TiposEquipo = new SelectList(await _context.tbl_cat_tipos_equipo.OrderBy(t => t.nombre_tipo).ToListAsync(), "id_tipo_equipo", "nombre_tipo", idTipo);
        ViewBag.EstatusEquipo = new SelectList(await _context.tbl_cat_estatus_equipo.OrderBy(s => s.id_estatus_equipo).ToListAsync(), "id_estatus_equipo", "nombre_estatus", idEstatus);
    }
}
