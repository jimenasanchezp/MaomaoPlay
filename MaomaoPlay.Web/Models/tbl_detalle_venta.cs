using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_detalle_venta")]
public class tbl_detalle_venta : AuditableEntity
{
    [Key]
    [Column("id_detalle_venta")]
    [Display(Name = "ID Detalle de Venta")]
    public int id_detalle_venta { get; set; }

    [Column("id_venta")]
    [Display(Name = "Venta")]
    public int id_venta { get; set; }

    [Column("id_producto")]
    [Display(Name = "Producto")]
    public int id_producto { get; set; }

    [Range(1, 9999)]
    [Column("cantidad")]
    [Display(Name = "Cantidad")]
    public int cantidad { get; set; } = 1;

    [Range(0.01, 999999.99)]
    [Column("precio_unitario")]
    [Display(Name = "Precio Unitario (MXN)")]
    public decimal precio_unitario { get; set; }

    [Range(0.01, 999999.99)]
    [Column("subtotal_linea")]
    [Display(Name = "Subtotal de Línea (MXN)")]
    public decimal subtotal_linea { get; set; }

    [ForeignKey(nameof(id_venta))]
    public virtual tbl_ventas? Venta { get; set; }

    [ForeignKey(nameof(id_producto))]
    public virtual tbl_productos? Producto { get; set; }
}
