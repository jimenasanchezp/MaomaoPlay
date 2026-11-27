using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_cat_categorias_juego")]
public class tbl_cat_categorias_juego : AuditableEntity
{
    [Key]
    [Column("id_categoria_juego")]
    [Display(Name = "ID Categoría de Juego")]
    public int id_categoria_juego { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(50)]
    [Column("nombre_categoria")]
    [Display(Name = "Nombre de Categoría")]
    public string nombre_categoria { get; set; } = string.Empty;

    [StringLength(150)]
    [Column("descripcion")]
    [Display(Name = "Descripción")]
    public string? descripcion { get; set; }

    public virtual ICollection<tbl_juegos> Juegos { get; set; } = new List<tbl_juegos>();
}
