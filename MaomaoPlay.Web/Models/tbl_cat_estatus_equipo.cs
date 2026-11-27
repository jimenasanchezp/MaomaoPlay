using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_cat_estatus_equipo")]
public class tbl_cat_estatus_equipo : AuditableEntity
{
    [Key]
    [Column("id_estatus_equipo")]
    [Display(Name = "ID Estatus de Equipo")]
    public int id_estatus_equipo { get; set; }

    [Required(ErrorMessage = "El nombre del estatus es obligatorio.")]
    [StringLength(30)]
    [Column("nombre_estatus")]
    [Display(Name = "Nombre del Estatus")]
    public string nombre_estatus { get; set; } = string.Empty;

    [Column("permite_renta")]
    [Display(Name = "¿Permite Renta?")]
    public bool permite_renta { get; set; } = true;

    public virtual ICollection<tbl_equipos> Equipos { get; set; } = new List<tbl_equipos>();
}
