using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_pagos")]
public class tbl_pagos : AuditableEntity
{
    [Key]
    [Column("id_pago")]
    [Display(Name = "ID Pago")]
    public int id_pago { get; set; }

    [Column("id_venta")]
    [Display(Name = "Venta")]
    public int id_venta { get; set; }

    [Column("id_metodo_pago")]
    [Display(Name = "Método de Pago")]
    public int id_metodo_pago { get; set; }

    [Range(0.01, 999999.99)]
    [Column("monto_pagado")]
    [Display(Name = "Monto Pagado (MXN)")]
    public decimal monto_pagado { get; set; }

    [Range(0, 999999.99)]
    [Column("cambio_entregado")]
    [Display(Name = "Cambio Entregado (MXN)")]
    public decimal cambio_entregado { get; set; } = 0.00m;

    [StringLength(50)]
    [Column("numero_operacion_voucher")]
    [Display(Name = "Referencia / Voucher")]
    public string? numero_operacion_voucher { get; set; }

    [Column("fecha_pago")]
    [Display(Name = "Fecha de Pago")]
    public DateTime fecha_pago { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(id_venta))]
    public virtual tbl_ventas? Venta { get; set; }

    [ForeignKey(nameof(id_metodo_pago))]
    public virtual tbl_cat_metodos_pago? MetodoPago { get; set; }
}
