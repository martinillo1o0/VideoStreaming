namespace Backend.DTOs;

public class CreadorContenidoDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string? Imagen { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
}
