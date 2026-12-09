using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class Video
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int VideoId { get; set; }
    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;
    [MaxLength(1000)]
    public string Descripcion { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? Imagen { get; set; }
    [Column(TypeName = "datetime2")]
    public DateTime FechaSubida { get; set; }
    public bool MayorEdad { get; set; }
    public int CreadorContenidoId { get; set; }
    [ForeignKey(nameof(CreadorContenidoId))]
    public virtual CreadorContenido CreadorContenido { get; set; } = null!;
}
