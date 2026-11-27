using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_mantenimiento")]
public class tbl_mantenimiento : AuditableEntity
{
    [Key]
    [Column("id_mantenimiento")]
    [Display(Name = "ID Mantenimiento")]
    public int id_mantenimiento { get; set; }

    [Column("id_equipo")]
    [Display(Name = "Estación / Equipo")]
    public int id_equipo { get; set; }

    [Column("id_usuario_tecnico")]
    [Display(Name = "Técnico Responsable")]
    public int id_usuario_tecnico { get; set; }

    [Required(ErrorMessage = "El tipo de mantenimiento es obligatorio.")]
    [StringLength(20)]
    [Column("tipo_mantenimiento")]
    [Display(Name = "Tipo de Mantenimiento")]
    public string tipo_mantenimiento { get; set; } = "Preventivo";

    [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
    [StringLength(250)]
    [Column("descripcion_problema")]
    [Display(Name = "Descripción del Problema")]
    public string descripcion_problema { get; set; } = string.Empty;

    [StringLength(250)]
    [Column("acciones_realizadas")]
    [Display(Name = "Acciones Realizadas")]
    public string? acciones_realizadas { get; set; }

    [Range(0, 999999.99)]
    [Column("costo_reparacion")]
    [Display(Name = "Costo de Reparación (MXN)")]
    public decimal costo_reparacion { get; set; } = 0.00m;

    [Column("fecha_ingreso")]
    [Display(Name = "Fecha de Ingreso")]
    public DateTime fecha_ingreso { get; set; } = DateTime.UtcNow;

    [Column("fecha_entrega")]
    [Display(Name = "Fecha de Entrega")]
    public DateTime? fecha_entrega { get; set; }

    [ForeignKey(nameof(id_equipo))]
    public virtual tbl_equipos? Equipo { get; set; }

    [ForeignKey(nameof(id_usuario_tecnico))]
    public virtual tbl_usuarios_empleados? UsuarioTecnico { get; set; }
}
