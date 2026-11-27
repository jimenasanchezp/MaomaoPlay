using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly MaomaoDbContext _context;

    public ClientesController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? q = null)
    {
        var query = _context.tbl_clientes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(c =>
                c.gamertag.ToLower().Contains(term) ||
                c.nombre_completo.ToLower().Contains(term) ||
                c.telefono.Contains(term));
        }

        ViewBag.Busqueda = q;
        var items = await query.OrderByDescending(x => x.puntos_lealtad).ThenBy(x => x.gamertag).ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_clientes
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_cliente == id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create() => View(new tbl_clientes { acepto_aviso_privacidad = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("gamertag,nombre_completo,telefono,correo_electronico,horas_totales_jugadas,puntos_lealtad,acepto_aviso_privacidad")] tbl_clientes item)
    {
        if (!item.acepto_aviso_privacidad)
        {
            ModelState.AddModelError(nameof(item.acepto_aviso_privacidad),
                "Es obligatorio aceptar el Aviso de Privacidad Integral (LFPDPPP) para registrar al cliente.");
        }

        if (!ModelState.IsValid)
        {
            return View(item);
        }

        item.gamertag = item.gamertag.Trim().TrimStart('@');
        item.fecha_registro = DateTime.UtcNow;
        item.fecha_aceptacion_privacidad = DateTime.UtcNow;

        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Cliente @{item.gamertag} registrado conforme a la LFPDPPP.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_clientes.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_cliente,gamertag,nombre_completo,telefono,correo_electronico,horas_totales_jugadas,puntos_lealtad,acepto_aviso_privacidad")] tbl_clientes item)
    {
        if (id != item.id_cliente) return NotFound();
        if (!item.acepto_aviso_privacidad)
        {
            ModelState.AddModelError(nameof(item.acepto_aviso_privacidad),
                "El consentimiento del Aviso de Privacidad (LFPDPPP) es obligatorio.");
        }
        if (!ModelState.IsValid) return View(item);

        var existing = await _context.tbl_clientes.FindAsync(id);
        if (existing == null) return NotFound();

        existing.gamertag = item.gamertag.Trim().TrimStart('@');
        existing.nombre_completo = item.nombre_completo;
        existing.telefono = item.telefono;
        existing.correo_electronico = item.correo_electronico;
        existing.horas_totales_jugadas = item.horas_totales_jugadas;
        existing.puntos_lealtad = item.puntos_lealtad;
        existing.acepto_aviso_privacidad = item.acepto_aviso_privacidad;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Expediente de @{existing.gamertag} actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_clientes.FirstOrDefaultAsync(m => m.id_cliente == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_clientes.FindAsync(id);
        if (item != null)
        {
            _context.tbl_clientes.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Cliente @{item.gamertag} dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}
