using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class CatEstatusRentaController : Controller
{
    private readonly MaomaoDbContext _context;

    public CatEstatusRentaController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_cat_estatus_renta.OrderBy(x => x.id_estatus_renta).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_renta
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_estatus_renta == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_cat_estatus_renta());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_estatus")] tbl_cat_estatus_renta item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estatus de renta registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_renta.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_estatus_renta,nombre_estatus")] tbl_cat_estatus_renta item)
    {
        if (id != item.id_estatus_renta) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_cat_estatus_renta.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_estatus = item.nombre_estatus;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Estatus de renta actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_estatus_renta.FirstOrDefaultAsync(m => m.id_estatus_renta == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_cat_estatus_renta.FindAsync(id);
        if (item != null)
        {
            _context.tbl_cat_estatus_renta.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Estatus de renta dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
