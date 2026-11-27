using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_cat_tipos_equipo")]
public class tbl_cat_tipos_equipo : AuditableEntity
{
    [Key]
    [Column("id_tipo_equipo")]
    [Display(Name = "ID Tipo de Equipo")]
    public int id_tipo_equipo { get; set; }

    [Required(ErrorMessage = "El nombre del tipo de equipo es obligatorio.")]
    [StringLength(50)]
    [Column("nombre_tipo")]
    [Display(Name = "Nombre del Tipo")]
    public string nombre_tipo { get; set; } = string.Empty;

    [StringLength(150)]
    [Column("descripcion")]
    [Display(Name = "Descripción")]
    public string? descripcion { get; set; }

    public virtual ICollection<tbl_equipos> Equipos { get; set; } = new List<tbl_equipos>();
}
