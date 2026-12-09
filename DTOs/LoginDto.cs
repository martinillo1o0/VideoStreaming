namespace Backend.DTOs;

public class LoginDto
{
    public string Correo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public int? MenorId { get; set; }
}

public class TokenDto
{
    public string Token { get; set; } = string.Empty;
}
