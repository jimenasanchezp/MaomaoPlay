using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_equipo_juegos")]
public class tbl_equipo_juegos : AuditableEntity
{
    [Column("id_equipo")]
    [Display(Name = "Estación / Equipo")]
    public int id_equipo { get; set; }

    [Column("id_juego")]
    [Display(Name = "Videojuego")]
    public int id_juego { get; set; }

    [DataType(DataType.Date)]
    [Column("fecha_instalacion")]
    [Display(Name = "Fecha de Instalación")]
    public DateTime fecha_instalacion { get; set; } = DateTime.UtcNow.Date;

    [StringLength(20)]
    [Column("version_instalada")]
    [Display(Name = "Versión Instalada")]
    public string? version_instalada { get; set; }

    [ForeignKey(nameof(id_equipo))]
    public virtual tbl_equipos? Equipo { get; set; }

    [ForeignKey(nameof(id_juego))]
    public virtual tbl_juegos? Juego { get; set; }
}
