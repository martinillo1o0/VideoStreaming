namespace Backend.DTOs;

public class TarjetaPagoDto
{
    public int Id { get; set; }
    public string NombreTitular { get; set; } = string.Empty;
    public string NumeroTarjeta { get; set; } = string.Empty;
    public string TipoTarjeta { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
}
