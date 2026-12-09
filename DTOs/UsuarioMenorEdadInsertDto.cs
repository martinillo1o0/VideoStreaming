namespace Backend.DTOs;

public class UsuarioMenorEdadInsertDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FechaCumpleanos { get; set; }
    public int UsuarioId { get; set; }
}
