using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_clientes")]
public class tbl_clientes : AuditableEntity
{
    [Key]
    [Column("id_cliente")]
    [Display(Name = "ID Cliente")]
    public int id_cliente { get; set; }

    [Required(ErrorMessage = "El Gamertag es obligatorio.")]
    [StringLength(30)]
    [Column("gamertag")]
    [Display(Name = "Gamertag")]
    public string gamertag { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100)]
    [Column("nombre_completo")]
    [Display(Name = "Nombre Completo")]
    public string nombre_completo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(15)]
    [Column("telefono")]
    [Display(Name = "Teléfono")]
    public string telefono { get; set; } = string.Empty;

    [StringLength(100)]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [Column("correo_electronico")]
    [Display(Name = "Correo Electrónico")]
    public string? correo_electronico { get; set; }

    [Column("fecha_registro")]
    [Display(Name = "Fecha de Registro")]
    public DateTime fecha_registro { get; set; } = DateTime.UtcNow;

    [Range(0, 99999.99)]
    [Column("horas_totales_jugadas")]
    [Display(Name = "Horas Totales Jugadas")]
    public decimal horas_totales_jugadas { get; set; } = 0.00m;

    [Range(0, 999999)]
    [Column("puntos_lealtad")]
    [Display(Name = "Puntos de Lealtad")]
    public int puntos_lealtad { get; set; } = 0;

    [Column("acepto_aviso_privacidad")]
    [Display(Name = "Aceptó Aviso de Privacidad (LFPDPPP)")]
    public bool acepto_aviso_privacidad { get; set; } = true;

    [Column("fecha_aceptacion_privacidad")]
    [Display(Name = "Fecha Aceptación Privacidad")]
    public DateTime fecha_aceptacion_privacidad { get; set; } = DateTime.UtcNow;

    public virtual ICollection<tbl_rentas_tiempo> Rentas { get; set; } = new List<tbl_rentas_tiempo>();
    public virtual ICollection<tbl_reportes_danos> ReportesDanos { get; set; } = new List<tbl_reportes_danos>();
    public virtual ICollection<tbl_ventas> Ventas { get; set; } = new List<tbl_ventas>();
}
