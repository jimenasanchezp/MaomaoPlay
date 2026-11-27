using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class TarifasTiempoController : Controller
{
    private readonly MaomaoDbContext _context;

    public TarifasTiempoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_tarifas_tiempo.OrderBy(x => x.minutos_duracion).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_tarifas_tiempo
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_tarifa == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_tarifas_tiempo { minutos_duracion = 60, precio = 35.00m, es_activo = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_tarifa,minutos_duracion,precio,es_activo")] tbl_tarifas_tiempo item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Tarifa de tiempo creada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_tarifas_tiempo.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_tarifa,nombre_tarifa,minutos_duracion,precio,es_activo")] tbl_tarifas_tiempo item)
    {
        if (id != item.id_tarifa) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_tarifas_tiempo.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_tarifa = item.nombre_tarifa;
        existing.minutos_duracion = item.minutos_duracion;
        existing.precio = item.precio;
        existing.es_activo = item.es_activo;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Tarifa de tiempo actualizada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_tarifas_tiempo.FirstOrDefaultAsync(m => m.id_tarifa == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_tarifas_tiempo.FindAsync(id);
        if (item != null)
        {
            _context.tbl_tarifas_tiempo.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Tarifa dada de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
