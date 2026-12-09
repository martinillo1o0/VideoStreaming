namespace Backend.DTOs;

public class TarjetaPagoInsertDto
{
    public string NombreTitular { get; set; } = string.Empty;
    public string NumeroTarjeta { get; set; } = string.Empty;
    public string TipoTarjeta { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
}
