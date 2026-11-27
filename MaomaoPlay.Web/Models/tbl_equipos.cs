using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_equipos")]
public class tbl_equipos : AuditableEntity
{
    [Key]
    [Column("id_equipo")]
    [Display(Name = "ID Equipo")]
    public int id_equipo { get; set; }

    [Required(ErrorMessage = "El código de estación es obligatorio.")]
    [StringLength(20)]
    [Column("codigo_equipo")]
    [Display(Name = "Código de Estación")]
    public string codigo_equipo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del equipo es obligatorio.")]
    [StringLength(50)]
    [Column("nombre_equipo")]
    [Display(Name = "Nombre del Equipo")]
    public string nombre_equipo { get; set; } = string.Empty;

    [Column("id_tipo_equipo")]
    [Display(Name = "Tipo de Equipo")]
    public int id_tipo_equipo { get; set; }

    [Column("id_estatus_equipo")]
    [Display(Name = "Estatus Operativo")]
    public int id_estatus_equipo { get; set; }

    [Required(ErrorMessage = "La dirección IPv4 es obligatoria.")]
    [StringLength(15)]
    [Column("direccion_ip")]
    [Display(Name = "Dirección IPv4")]
    public string direccion_ip { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección MAC es obligatoria.")]
    [StringLength(17)]
    [Column("direccion_mac")]
    [Display(Name = "Dirección MAC")]
    public string direccion_mac { get; set; } = string.Empty;

    [StringLength(250)]
    [Column("especificaciones")]
    [Display(Name = "Especificaciones de Hardware")]
    public string? especificaciones { get; set; }

    [DataType(DataType.Date)]
    [Column("fecha_adquisicion")]
    [Display(Name = "Fecha de Adquisición")]
    public DateTime fecha_adquisicion { get; set; } = DateTime.UtcNow.Date;

    [ForeignKey(nameof(id_tipo_equipo))]
    public virtual tbl_cat_tipos_equipo? TipoEquipo { get; set; }

    [ForeignKey(nameof(id_estatus_equipo))]
    public virtual tbl_cat_estatus_equipo? EstatusEquipo { get; set; }

    public virtual ICollection<tbl_equipo_juegos> EquipoJuegos { get; set; } = new List<tbl_equipo_juegos>();
    public virtual ICollection<tbl_rentas_tiempo> Rentas { get; set; } = new List<tbl_rentas_tiempo>();
    public virtual ICollection<tbl_mantenimiento> Mantenimientos { get; set; } = new List<tbl_mantenimiento>();
    public virtual ICollection<tbl_reportes_danos> ReportesDanos { get; set; } = new List<tbl_reportes_danos>();
}
