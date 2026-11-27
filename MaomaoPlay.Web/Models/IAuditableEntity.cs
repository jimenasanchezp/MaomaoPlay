using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

public interface IAuditableEntity
{
    bool eliminado { get; set; }
    DateTime fecha_creacion { get; set; }
    DateTime? fecha_modificacion { get; set; }
    DateTime? fecha_eliminacion { get; set; }
    int id_usuario_crea { get; set; }
    int? id_usuario_modifica { get; set; }
    int? id_usuario_elimina { get; set; }

    tbl_usuarios_empleados? UsuarioCrea { get; set; }
    tbl_usuarios_empleados? UsuarioModifica { get; set; }
    tbl_usuarios_empleados? UsuarioElimina { get; set; }
}

public abstract class AuditableEntity : IAuditableEntity
{
    [Column("eliminado")]
    [Display(Name = "Eliminado (Baja Lógica)")]
    public bool eliminado { get; set; } = false;

    [NotMapped]
    public bool Eliminado
    {
        get => eliminado;
        set => eliminado = value;
    }

    [Column("fecha_creacion")]
    [Display(Name = "Fecha de Creación (UTC)")]
    public DateTime fecha_creacion { get; set; } = DateTime.UtcNow;

    [Column("fecha_modificacion")]
    [Display(Name = "Fecha de Modificación (UTC)")]
    public DateTime? fecha_modificacion { get; set; }

    [Column("fecha_eliminacion")]
    [Display(Name = "Fecha de Eliminación (UTC)")]
    public DateTime? fecha_eliminacion { get; set; }

    [Column("id_usuario_crea")]
    [Display(Name = "ID Usuario Creador")]
    public int id_usuario_crea { get; set; } = 1;

    [Column("id_usuario_modifica")]
    [Display(Name = "ID Usuario Modificador")]
    public int? id_usuario_modifica { get; set; }

    [Column("id_usuario_elimina")]
    [Display(Name = "ID Usuario Eliminador")]
    public int? id_usuario_elimina { get; set; }

    [ForeignKey(nameof(id_usuario_crea))]
    public virtual tbl_usuarios_empleados? UsuarioCrea { get; set; }

    [ForeignKey(nameof(id_usuario_modifica))]
    public virtual tbl_usuarios_empleados? UsuarioModifica { get; set; }

    [ForeignKey(nameof(id_usuario_elimina))]
    public virtual tbl_usuarios_empleados? UsuarioElimina { get; set; }
}
