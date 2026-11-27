using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_reportes_danos")]
public class tbl_reportes_danos : AuditableEntity
{
    [Key]
    [Column("id_reporte_dano")]
    [Display(Name = "ID Reporte de Daño")]
    public int id_reporte_dano { get; set; }

    [Column("id_equipo")]
    [Display(Name = "Estación / Equipo")]
    public int id_equipo { get; set; }

    [Column("id_cliente")]
    [Display(Name = "Cliente Responsable")]
    public int id_cliente { get; set; }

    [Column("id_usuario_reporta")]
    [Display(Name = "Empleado que Reporta")]
    public int id_usuario_reporta { get; set; }

    [Required(ErrorMessage = "El periférico afectado es obligatorio.")]
    [StringLength(50)]
    [Column("periferico_afectado")]
    [Display(Name = "Periférico Afectado")]
    public string periferico_afectado { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del daño es obligatoria.")]
    [StringLength(250)]
    [Column("descripcion_dano")]
    [Display(Name = "Descripción del Daño")]
    public string descripcion_dano { get; set; } = string.Empty;

    [Range(0, 999999.99)]
    [Column("monto_cobrado")]
    [Display(Name = "Monto de Reposición (MXN)")]
    public decimal monto_cobrado { get; set; } = 0.00m;

    [Column("fecha_reporte")]
    [Display(Name = "Fecha del Reporte")]
    public DateTime fecha_reporte { get; set; } = DateTime.UtcNow;

    [Column("es_pagado")]
    [Display(Name = "¿Pagado?")]
    public bool es_pagado { get; set; } = false;

    [ForeignKey(nameof(id_equipo))]
    public virtual tbl_equipos? Equipo { get; set; }

    [ForeignKey(nameof(id_cliente))]
    public virtual tbl_clientes? Cliente { get; set; }

    [ForeignKey(nameof(id_usuario_reporta))]
    public virtual tbl_usuarios_empleados? UsuarioReporta { get; set; }
}
