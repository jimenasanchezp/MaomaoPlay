using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_permisos")]
public class tbl_permisos : AuditableEntity
{
    [Key]
    [Column("id_permiso")]
    [Display(Name = "ID Permiso")]
    public int id_permiso { get; set; }

    [Required(ErrorMessage = "La clave del permiso es obligatoria.")]
    [StringLength(40)]
    [Column("clave_permiso")]
    [Display(Name = "Clave de Permiso")]
    public string clave_permiso { get; set; } = string.Empty;

    [Required(ErrorMessage = "El módulo es obligatorio.")]
    [StringLength(40)]
    [Column("modulo")]
    [Display(Name = "Módulo")]
    public string modulo { get; set; } = string.Empty;

    [StringLength(150)]
    [Column("descripcion")]
    [Display(Name = "Descripción")]
    public string? descripcion { get; set; }

    public virtual ICollection<tbl_rol_permisos> RolPermisos { get; set; } = new List<tbl_rol_permisos>();
}
