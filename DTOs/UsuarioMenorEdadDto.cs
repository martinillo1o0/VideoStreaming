namespace Backend.DTOs;

public class UsuarioMenorEdadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FechaCumpleanos { get; set; }
    public int UsuarioId { get; set; }
}
