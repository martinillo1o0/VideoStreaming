using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class Usuario
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UsuarioId { get; set; }
    [MaxLength(80)]
    public string Nombres { get; set; } = string.Empty;
    [MaxLength(80)]
    public string Apellidos { get; set; } = string.Empty;
    [Column(TypeName = "date")]
    public DateOnly FechaNacimiento { get; set; }
    [MaxLength(150)]
    public string Correo { get; set; } = string.Empty;
    [MaxLength(500)]
    public string ContrasenaHash { get; set; } = string.Empty;
    [MaxLength(120)]
    public string Ubicacion { get; set; } = string.Empty;
    public virtual CreadorContenido? CreadorContenido { get; set; }
    public virtual ICollection<TarjetaPago> TarjetasPago { get; set; } = new List<TarjetaPago>();
    public virtual ICollection<UsuarioMenorEdad> UsuariosMenorEdad { get; set; } = new List<UsuarioMenorEdad>();
}
