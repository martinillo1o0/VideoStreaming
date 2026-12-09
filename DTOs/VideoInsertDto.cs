namespace Backend.DTOs;

public class VideoInsertDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string? Imagen { get; set; }
    public bool? MayorEdad { get; set; }
    public int CreadorContenidoId { get; set; }
}
