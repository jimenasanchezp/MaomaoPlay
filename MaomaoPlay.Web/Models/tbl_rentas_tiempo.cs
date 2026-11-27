using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_rentas_tiempo")]
public class tbl_rentas_tiempo : AuditableEntity
{
    [Key]
    [Column("id_renta")]
    [Display(Name = "ID Renta")]
    public int id_renta { get; set; }

    [Required(ErrorMessage = "El folio de renta es obligatorio.")]
    [StringLength(20)]
    [Column("folio_renta")]
    [Display(Name = "Folio de Renta")]
    public string folio_renta { get; set; } = string.Empty;

    [Column("id_equipo")]
    [Display(Name = "Estación / Equipo")]
    public int id_equipo { get; set; }

    [Column("id_cliente")]
    [Display(Name = "Cliente")]
    public int id_cliente { get; set; }

    [Column("id_tarifa")]
    [Display(Name = "Tarifa de Tiempo")]
    public int id_tarifa { get; set; }

    [Column("id_usuario_cajero")]
    [Display(Name = "Cajero")]
    public int id_usuario_cajero { get; set; }

    [Column("id_estatus_renta")]
    [Display(Name = "Estatus de Renta")]
    public int id_estatus_renta { get; set; }

    [Column("fecha_hora_inicio")]
    [Display(Name = "Fecha/Hora Inicio")]
    public DateTime fecha_hora_inicio { get; set; } = DateTime.UtcNow;

    [Column("fecha_hora_fin")]
    [Display(Name = "Fecha/Hora Fin")]
    public DateTime? fecha_hora_fin { get; set; }

    [Range(1, 2880)]
    [Column("minutos_contratados")]
    [Display(Name = "Minutos Contratados")]
    public int minutos_contratados { get; set; } = 60;

    [Range(0, 2880)]
    [Column("minutos_consumidos")]
    [Display(Name = "Minutos Consumidos")]
    public int minutos_consumidos { get; set; } = 0;

    [Range(0, 999999.99)]
    [Column("monto_tiempo")]
    [Display(Name = "Monto por Tiempo (MXN)")]
    public decimal monto_tiempo { get; set; }

    [ForeignKey(nameof(id_equipo))]
    public virtual tbl_equipos? Equipo { get; set; }

    [ForeignKey(nameof(id_cliente))]
    public virtual tbl_clientes? Cliente { get; set; }

    [ForeignKey(nameof(id_tarifa))]
    public virtual tbl_tarifas_tiempo? Tarifa { get; set; }

    [ForeignKey(nameof(id_usuario_cajero))]
    public virtual tbl_usuarios_empleados? UsuarioCajero { get; set; }

    [ForeignKey(nameof(id_estatus_renta))]
    public virtual tbl_cat_estatus_renta? EstatusRenta { get; set; }

    public virtual ICollection<tbl_ventas> Ventas { get; set; } = new List<tbl_ventas>();
}
