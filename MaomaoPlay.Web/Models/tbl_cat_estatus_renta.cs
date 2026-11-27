using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_cat_estatus_renta")]
public class tbl_cat_estatus_renta : AuditableEntity
{
    [Key]
    [Column("id_estatus_renta")]
    [Display(Name = "ID Estatus de Renta")]
    public int id_estatus_renta { get; set; }

    [Required(ErrorMessage = "El nombre del estatus de renta es obligatorio.")]
    [StringLength(30)]
    [Column("nombre_estatus")]
    [Display(Name = "Nombre del Estatus")]
    public string nombre_estatus { get; set; } = string.Empty;

    public virtual ICollection<tbl_rentas_tiempo> Rentas { get; set; } = new List<tbl_rentas_tiempo>();
}
