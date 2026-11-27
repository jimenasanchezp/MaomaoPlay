using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_ventas")]
public class tbl_ventas : AuditableEntity
{
    [Key]
    [Column("id_venta")]
    [Display(Name = "ID Venta")]
    public int id_venta { get; set; }

    [Required(ErrorMessage = "El folio de venta es obligatorio.")]
    [StringLength(20)]
    [Column("folio_venta")]
    [Display(Name = "Folio de Venta")]
    public string folio_venta { get; set; } = string.Empty;

    [Column("id_cliente")]
    [Display(Name = "Cliente")]
    public int id_cliente { get; set; }

    [Column("id_usuario_cajero")]
    [Display(Name = "Cajero")]
    public int id_usuario_cajero { get; set; }

    [Column("id_renta")]
    [Display(Name = "Renta Vinculada")]
    public int? id_renta { get; set; }

    [Range(0, 999999.99)]
    [Column("subtotal")]
    [Display(Name = "Subtotal (MXN)")]
    public decimal subtotal { get; set; } = 0.00m;

    [Range(0, 999999.99)]
    [Column("total_descuento")]
    [Display(Name = "Total Descuento (MXN)")]
    public decimal total_descuento { get; set; } = 0.00m;

    [Range(0, 999999.99)]
    [Column("total_neto")]
    [Display(Name = "Total Neto (MXN)")]
    public decimal total_neto { get; set; } = 0.00m;

    [Column("fecha_venta")]
    [Display(Name = "Fecha de Venta")]
    public DateTime fecha_venta { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(id_cliente))]
    public virtual tbl_clientes? Cliente { get; set; }

    [ForeignKey(nameof(id_usuario_cajero))]
    public virtual tbl_usuarios_empleados? UsuarioCajero { get; set; }

    [ForeignKey(nameof(id_renta))]
    public virtual tbl_rentas_tiempo? Renta { get; set; }

    public virtual ICollection<tbl_detalle_venta> DetallesVenta { get; set; } = new List<tbl_detalle_venta>();
    public virtual ICollection<tbl_pagos> Pagos { get; set; } = new List<tbl_pagos>();
}
