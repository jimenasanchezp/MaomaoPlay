using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_bitacora_accesos")]
public class tbl_bitacora_accesos : AuditableEntity
{
    [Key]
    [Column("id_bitacora")]
    [Display(Name = "ID Bitácora")]
    public int id_bitacora { get; set; }

    [Column("id_usuario")]
    [Display(Name = "Usuario / Empleado")]
    public int id_usuario { get; set; }

    [Required(ErrorMessage = "La dirección IP es obligatoria.")]
    [StringLength(45)]
    [Column("direccion_ip")]
    [Display(Name = "Dirección IP")]
    public string direccion_ip { get; set; } = "127.0.0.1";

    [Required(ErrorMessage = "El tipo de evento es obligatorio.")]
    [StringLength(50)]
    [Column("tipo_evento")]
    [Display(Name = "Tipo de Evento")]
    public string tipo_evento { get; set; } = "LOGIN_EXITOSO";

    [Column("fecha_hora")]
    [Display(Name = "Fecha y Hora (UTC)")]
    public DateTime fecha_hora { get; set; } = DateTime.UtcNow;

    [StringLength(250)]
    [Column("detalles")]
    [Display(Name = "Detalles del Evento")]
    public string? detalles { get; set; }

    [ForeignKey(nameof(id_usuario))]
    public virtual tbl_usuarios_empleados? Usuario { get; set; }
}
