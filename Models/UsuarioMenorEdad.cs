using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class UsuarioMenorEdad
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UsuarioMenorEdadId { get; set; }
    [MaxLength(80)]
    public string Nombre { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Apellidos { get; set; } = string.Empty;
    [Column(TypeName = "date")]
    public DateOnly FechaCumpleanos { get; set; }
    public int UsuarioId { get; set; }
    [ForeignKey(nameof(UsuarioId))]
    public virtual Usuario Usuario { get; set; } = null!;
}
