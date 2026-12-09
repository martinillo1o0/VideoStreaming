using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class CreadorContenido
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CreadorContenidoId { get; set; }
    public int UsuarioId { get; set; }
    [MaxLength(500)]
    public string? Imagen { get; set; }
    [ForeignKey(nameof(UsuarioId))]
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
}
