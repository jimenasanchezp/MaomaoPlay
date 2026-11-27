using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_usuarios_empleados")]
public class tbl_usuarios_empleados : AuditableEntity
{
    [Key]
    [Column("id_usuario")]
    [Display(Name = "ID Usuario")]
    public int id_usuario { get; set; }

    [Column("id_rol")]
    [Display(Name = "Rol RBAC")]
    public int id_rol { get; set; }

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(30)]
    [Column("nombre_usuario")]
    [Display(Name = "Nombre de Usuario")]
    public string nombre_usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(100)]
    [Column("nombre_completo")]
    [Display(Name = "Nombre Completo")]
    public string nombre_completo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo institucional es obligatorio.")]
    [StringLength(100)]
    [EmailAddress]
    [Column("correo_institucional")]
    [Display(Name = "Correo Institucional")]
    public string correo_institucional { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    [Column("password_hash")]
    [Display(Name = "Hash Criptográfico")]
    public string password_hash { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    [Column("password_salt")]
    [Display(Name = "Salt Criptográfico")]
    public string password_salt { get; set; } = string.Empty;

    [Column("es_activo")]
    [Display(Name = "¿Cuenta Activa?")]
    public bool es_activo { get; set; } = true;

    [Column("ultimo_login")]
    [Display(Name = "Último Login (UTC)")]
    public DateTime? ultimo_login { get; set; }

    [ForeignKey(nameof(id_rol))]
    public virtual tbl_roles? Rol { get; set; }

    public virtual ICollection<tbl_rentas_tiempo> RentasCajero { get; set; } = new List<tbl_rentas_tiempo>();
    public virtual ICollection<tbl_mantenimiento> MantenimientosTecnico { get; set; } = new List<tbl_mantenimiento>();
    public virtual ICollection<tbl_reportes_danos> ReportesDanosReporta { get; set; } = new List<tbl_reportes_danos>();
    public virtual ICollection<tbl_ventas> VentasCajero { get; set; } = new List<tbl_ventas>();
    public virtual ICollection<tbl_bitacora_accesos> BitacoraAccesos { get; set; } = new List<tbl_bitacora_accesos>();
}
