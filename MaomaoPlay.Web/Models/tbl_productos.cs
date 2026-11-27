using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_productos")]
public class tbl_productos : AuditableEntity
{
    [Key]
    [Column("id_producto")]
    [Display(Name = "ID Producto")]
    public int id_producto { get; set; }

    [Required(ErrorMessage = "El código de barras es obligatorio.")]
    [StringLength(30)]
    [Column("codigo_barras")]
    [Display(Name = "Código de Barras")]
    public string codigo_barras { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(80)]
    [Column("nombre_producto")]
    [Display(Name = "Nombre del Producto")]
    public string nombre_producto { get; set; } = string.Empty;

    [Range(0.01, 999999.99, ErrorMessage = "El precio de venta debe ser mayor a $0.00.")]
    [Column("precio_venta")]
    [Display(Name = "Precio de Venta (MXN)")]
    public decimal precio_venta { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "El costo unitario debe ser mayor a $0.00.")]
    [Column("costo_unitario")]
    [Display(Name = "Costo Unitario (MXN)")]
    public decimal costo_unitario { get; set; }

    [Range(0, 999999)]
    [Column("stock_actual")]
    [Display(Name = "Stock Actual")]
    public int stock_actual { get; set; } = 0;

    [Range(0, 999999)]
    [Column("stock_minimo")]
    [Display(Name = "Stock Mínimo")]
    public int stock_minimo { get; set; } = 5;

    [Column("es_activo")]
    [Display(Name = "¿Producto Activo?")]
    public bool es_activo { get; set; } = true;

    public virtual ICollection<tbl_detalle_venta> DetallesVenta { get; set; } = new List<tbl_detalle_venta>();
}
