using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_roles")]
public class tbl_roles : AuditableEntity
{
    [Key]
    [Column("id_rol")]
    [Display(Name = "ID Rol")]
    public int id_rol { get; set; }

    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(40)]
    [Column("nombre_rol")]
    [Display(Name = "Nombre del Rol RBAC")]
    public string nombre_rol { get; set; } = string.Empty;

    [StringLength(150)]
    [Column("descripcion")]
    [Display(Name = "Descripción")]
    public string? descripcion { get; set; }

    public virtual ICollection<tbl_rol_permisos> RolPermisos { get; set; } = new List<tbl_rol_permisos>();
    public virtual ICollection<tbl_usuarios_empleados> Usuarios { get; set; } = new List<tbl_usuarios_empleados>();
}
