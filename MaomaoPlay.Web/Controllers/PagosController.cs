using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Models;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

[Authorize]
public class PagosController : Controller
{
    private readonly MaomaoDbContext _context;

    public PagosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_pagos
            .Include(p => p.Venta)
            .Include(p => p.MetodoPago)
            .OrderByDescending(p => p.id_pago)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_pagos
            .Include(p => p.Venta)
            .Include(p => p.MetodoPago)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_pago == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCombosAsync();
        return View(new tbl_pagos { fecha_pago = DateTime.UtcNow, monto_pagado = 100.00m });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("id_venta,id_metodo_pago,monto_pagado,cambio_entregado,numero_operacion_voucher,fecha_pago")] tbl_pagos item)
    {
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Pago registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_pagos.FindAsync(id);
        if (item == null) return NotFound();
        await CargarCombosAsync(item);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("id_pago,id_venta,id_metodo_pago,monto_pagado,cambio_entregado,numero_operacion_voucher,fecha_pago")] tbl_pagos item)
    {
        if (id != item.id_pago) return NotFound();
        if (!ModelState.IsValid)
        {
            await CargarCombosAsync(item);
            return View(item);
        }

        var existing = await _context.tbl_pagos.FindAsync(id);
        if (existing == null) return NotFound();

        existing.id_venta = item.id_venta;
        existing.id_metodo_pago = item.id_metodo_pago;
        existing.monto_pagado = item.monto_pagado;
        existing.cambio_entregado = item.cambio_entregado;
        existing.numero_operacion_voucher = item.numero_operacion_voucher;
        existing.fecha_pago = item.fecha_pago;

        _context.Update(existing);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Pago actualizado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_pagos
            .Include(p => p.Venta)
            .Include(p => p.MetodoPago)
            .FirstOrDefaultAsync(m => m.id_pago == id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.tbl_pagos.FindAsync(id);
        if (item != null)
        {
            _context.tbl_pagos.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Pago dado de baja lógicamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCombosAsync(tbl_pagos? item = null)
    {
        ViewBag.Ventas = new SelectList(await _context.tbl_ventas.OrderByDescending(v => v.id_venta).ToListAsync(), "id_venta", "folio_venta", item?.id_venta);
        ViewBag.MetodosPago = new SelectList(await _context.tbl_cat_metodos_pago.OrderBy(m => m.id_metodo_pago).ToListAsync(), "id_metodo_pago", "nombre_metodo", item?.id_metodo_pago);
    }
}
