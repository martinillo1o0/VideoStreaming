using System.Security.Claims;

namespace Backend.Services;

public class SesionService
{
    private readonly IHttpContextAccessor _accessor;
    public SesionService(IHttpContextAccessor accessor) => _accessor = accessor;
    public int UsuarioId => int.TryParse(_accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : 0;
    public int? MenorId => int.TryParse(_accessor.HttpContext?.User.FindFirstValue("menorId"), out int id) ? id : null;
}

public static class Edad
{
    public static bool EsMayor(DateOnly fecha) =>
        fecha <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-18);
}
