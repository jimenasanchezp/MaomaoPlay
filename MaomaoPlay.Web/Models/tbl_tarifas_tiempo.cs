using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_tarifas_tiempo")]
public class tbl_tarifas_tiempo : AuditableEntity
{
    [Key]
    [Column("id_tarifa")]
    [Display(Name = "ID Tarifa")]
    public int id_tarifa { get; set; }

    [Required(ErrorMessage = "El nombre de la tarifa es obligatorio.")]
    [StringLength(50)]
    [Column("nombre_tarifa")]
    [Display(Name = "Nombre de Tarifa")]
    public string nombre_tarifa { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "La duración debe ser mayor a 0 minutos.")]
    [Column("minutos_duracion")]
    [Display(Name = "Duración (Minutos)")]
    public int minutos_duracion { get; set; } = 60;

    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor a $0.00.")]
    [Column("precio")]
    [Display(Name = "Precio (MXN)")]
    public decimal precio { get; set; }

    [Column("es_activo")]
    [Display(Name = "¿Tarifa Activa?")]
    public bool es_activo { get; set; } = true;

    public virtual ICollection<tbl_rentas_tiempo> Rentas { get; set; } = new List<tbl_rentas_tiempo>();
}
