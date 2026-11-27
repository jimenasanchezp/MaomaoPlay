using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MaomaoPlay.Web.Models;

[Table("tbl_juegos")]
public class tbl_juegos : AuditableEntity
{
    [Key]
    [Column("id_juego")]
    [Display(Name = "ID Juego")]
    public int id_juego { get; set; }

    [Required(ErrorMessage = "El título del videojuego es obligatorio.")]
    [StringLength(100)]
    [Column("titulo")]
    [Display(Name = "Título del Videojuego")]
    public string titulo { get; set; } = string.Empty;

    [Column("id_categoria_juego")]
    [Display(Name = "Categoría")]
    public int id_categoria_juego { get; set; }

    [Required]
    [StringLength(10)]
    [Column("clasificacion_edad")]
    [Display(Name = "Clasificación ESRB")]
    public string clasificacion_edad { get; set; } = "T";

    [Range(1, 100)]
    [Column("max_jugadores")]
    [Display(Name = "Máximo de Jugadores")]
    public int max_jugadores { get; set; } = 1;

    [StringLength(80)]
    [Column("desarrollador")]
    [Display(Name = "Desarrollador / Publisher")]
    public string? desarrollador { get; set; }

    [Column("es_activo")]
    [Display(Name = "¿Juego Activo?")]
    public bool es_activo { get; set; } = true;

    [ForeignKey(nameof(id_categoria_juego))]
    public virtual tbl_cat_categorias_juego? CategoriaJuego { get; set; }

    public virtual ICollection<tbl_equipo_juegos> EquipoJuegos { get; set; } = new List<tbl_equipo_juegos>();
}
