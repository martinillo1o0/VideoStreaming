namespace Backend.DTOs;

public class UsuarioUpdateDto
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly FechaNacimiento { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}
