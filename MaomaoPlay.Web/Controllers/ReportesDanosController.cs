using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class ReportesDanosController : Controller
{
    private readonly MaomaoDbContext _context;

    public ReportesDanosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_reportes_danos
            .Include(d => d.Equipo)
            .Include(d => d.Cliente)
            .Include(d => d.UsuarioReporta)
            .OrderByDescending(d => d.id_reporte_dano)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_reportes_danos
            .Include(d => d.Equipo)
            .Include(d => d.Cliente)
            .Include(d => d.UsuarioReporta)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_reporte_dano == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_reportes_danos { fecha_reporte = DateTime.UtcNow });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_equipo,id_cliente,id_usuario_reporta,periferico_afectado,descripcion_dano,monto_cobrado,fecha_reporte,es_pagado")] tbl_reportes_danos item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reporte de daño registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_reportes_danos.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_reporte_dano,id_equipo,id_cliente,id_usuario_reporta,periferico_afectado,descripcion_dano,monto_cobrado,fecha_reporte,es_pagado")] tbl_reportes_danos item)
    {
        if (id != item.id_reporte_dano) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_reportes_danos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.id_equipo = item.id_equipo;
        existing.id_cliente = item.id_cliente;
        existing.id_usuario_reporta = item.id_usuario_reporta;
        existing.periferico_afectado = item.periferico_afectado;
        existing.descripcion_dano = item.descripcion_dano;
        existing.monto_cobrado = item.monto_cobrado;
        existing.fecha_reporte = item.fecha_reporte;
        existing.es_pagado = item.es_pagado;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reporte de daño actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_reportes_danos
            .Include(d => d.Equipo)
            .Include(d => d.Cliente)
            .FirstOrDefaultAsync(m => m.id_reporte_dano == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_reportes_danos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_reportes_danos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Reporte de daño dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_reportes_danos? item = null)
    {
        ViewBag.Equipos = new SelectList(await _context.tbl_equipos.OrderBy(e => e.codigo_equipo).ToListAsync(), "id_equipo", "codigo_equipo", item?.id_equipo);
        ViewBag.Clientes = new SelectList(await _context.tbl_clientes.OrderBy(c => c.gamertag).ToListAsync(), "id_cliente", "gamertag", item?.id_cliente);
        ViewBag.Usuarios = new SelectList(await _context.tbl_usuarios_empleados.OrderBy(u => u.nombre_completo).ToListAsync(), "id_usuario", "nombre_completo", item?.id_usuario_reporta);
    }
}
