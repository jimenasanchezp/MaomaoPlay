using MaomaoPlay.Web.Data;
using MaomaoPlay.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaomaoPlay.Web.Controllers;

/// <summary>
/// Bitácora de accesos de SOLO LECTURA. Los eventos únicamente los escribe el sistema
/// (login, logout, cierre de caja...). No existe Create/Edit/Delete para evitar manipular la auditoría.
/// </summary>
[Authorize]
public class BitacoraAccesosController : Controller
{
    private readonly MaomaoDbContext _context;

    public BitacoraAccesosController(MaomaoDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var items = await _context.tbl_bitacora_accesos
            .AsNoTracking()
            .Include(b => b.Usuario)
            .OrderByDescending(b => b.id_bitacora)
            .Take(1000)
            .ToListAsync();
        return View(items);
    }

    [SoloAdministradorGeneral]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.tbl_bitacora_accesos
            .AsNoTracking()
            .Include(b => b.Usuario)
            .Include(x => x.UsuarioCrea).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioModifica).ThenInclude(u => u!.Rol)
            .Include(x => x.UsuarioElimina).ThenInclude(u => u!.Rol)
            .FirstOrDefaultAsync(m => m.id_bitacora == id);
        return item == null ? NotFound() : View(item);
    }
}
