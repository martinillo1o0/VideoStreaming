using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class TarjetaPago
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TarjetaPagoId { get; set; }
    [MaxLength(120)]
    public string NombreTitular { get; set; } = string.Empty;
    [MaxLength(4)]
    public string NumeroTarjeta { get; set; } = string.Empty;
    [MaxLength(20)]
    public string TipoTarjeta { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    [ForeignKey(nameof(UsuarioId))]
    public virtual Usuario Usuario { get; set; } = null!;
}
