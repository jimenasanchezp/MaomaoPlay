using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_cat_metodos_pago")]
public class tbl_cat_metodos_pago : AuditableEntity
{
    [Key]
    [Column("id_metodo_pago")]
    [Display(Name = "ID Método de Pago")]
    public int id_metodo_pago { get; set; }

    [Required(ErrorMessage = "El nombre del método de pago es obligatorio.")]
    [StringLength(50)]
    [Column("nombre_metodo")]
    [Display(Name = "Método de Pago")]
    public string nombre_metodo { get; set; } = string.Empty;

    [Column("requiere_referencia")]
    [Display(Name = "¿Requiere Referencia/Voucher?")]
    public bool requiere_referencia { get; set; } = false;

    public virtual ICollection<tbl_pagos> Pagos { get; set; } = new List<tbl_pagos>();
}
