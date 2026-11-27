using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class CatMetodosPagoController : Controller
{
    private readonly MaomaoDbContext _context;

    public CatMetodosPagoController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_cat_metodos_pago.OrderBy(x => x.id_metodo_pago).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_metodos_pago
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_metodo_pago == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_cat_metodos_pago());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("nombre_metodo,requiere_referencia")] tbl_cat_metodos_pago item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Método de pago registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_metodos_pago.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_metodo_pago,nombre_metodo,requiere_referencia")] tbl_cat_metodos_pago item)
    {
        if (id != item.id_metodo_pago) return NotFound();
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_cat_metodos_pago.FindAsync(id);
        if (existing == null) return NotFound();

        existing.nombre_metodo = item.nombre_metodo;
        existing.requiere_referencia = item.requiere_referencia;
        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Método de pago actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_cat_metodos_pago.FirstOrDefaultAsync(m => m.id_metodo_pago == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_cat_metodos_pago.FindAsync(id);
        if (item != null)
        {
            _context.tbl_cat_metodos_pago.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Método de pago dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
