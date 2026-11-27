using System.Security.Claims;
using MaomaoPlay.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MaomaoPlay.Web.Security;

public class InterceptorAuditoria : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public InterceptorAuditoria(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        SellarAuditoria(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        SellarAuditoria(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void SellarAuditoria(DbContext? context)
    {
        if (context == null) return;

        var idUsuarioActual = ObtenerIdUsuarioSesion();
        var ahoraUtc = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.id_usuario_crea = idUsuarioActual;
                    entry.Entity.fecha_creacion = ahoraUtc;
                    entry.Entity.eliminado = false;
                    entry.Entity.id_usuario_modifica = null;
                    entry.Entity.fecha_modificacion = null;
                    entry.Entity.id_usuario_elimina = null;
                    entry.Entity.fecha_eliminacion = null;
                    break;

                case EntityState.Modified:
                    // Proteger campos de creación como inmutables
                    entry.Property(x => x.id_usuario_crea).IsModified = false;
                    entry.Property(x => x.fecha_creacion).IsModified = false;

                    if (entry.Entity.eliminado && entry.Property(x => x.eliminado).IsModified)
                    {
                        entry.Entity.id_usuario_elimina = idUsuarioActual;
                        entry.Entity.fecha_eliminacion = ahoraUtc;
                    }
                    else
                    {
                        entry.Entity.id_usuario_modifica = idUsuarioActual;
                        entry.Entity.fecha_modificacion = ahoraUtc;
                    }
                    break;

                case EntityState.Deleted:
                    // BLOQUEA el DELETE físico y lo convierte en Baja Lógica sellada
                    entry.State = EntityState.Modified;
                    entry.Property(x => x.id_usuario_crea).IsModified = false;
                    entry.Property(x => x.fecha_creacion).IsModified = false;
                    entry.Entity.eliminado = true;
                    entry.Entity.id_usuario_elimina = idUsuarioActual;
                    entry.Entity.fecha_eliminacion = ahoraUtc;
                    break;
            }
        }
    }

    private int ObtenerIdUsuarioSesion()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated == true)
        {
            var claim = user.FindFirst("id_usuario")?.Value
                        ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(claim, out var idUsuario) && idUsuario > 0)
            {
                return idUsuario;
            }
        }

        // Usuario semilla / sistema (ID 1 = admin_lore) cuando la acción ocurre antes de iniciar sesión
        return 1;
    }
}
