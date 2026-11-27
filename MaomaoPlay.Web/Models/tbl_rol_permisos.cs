using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_rol_permisos")]
public class tbl_rol_permisos : AuditableEntity
{
    [Column("id_rol")]
    [Display(Name = "Rol")]
    public int id_rol { get; set; }

    [Column("id_permiso")]
    [Display(Name = "Permiso")]
    public int id_permiso { get; set; }

    [Column("fecha_asignacion")]
    [Display(Name = "Fecha de Asignación")]
    public DateTime fecha_asignacion { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(id_rol))]
    public virtual tbl_roles? Rol { get; set; }

    [ForeignKey(nameof(id_permiso))]
    public virtual tbl_permisos? Permiso { get; set; }
}
