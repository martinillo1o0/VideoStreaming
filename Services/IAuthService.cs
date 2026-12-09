using Backend.DTOs;

namespace Backend.Services;

public interface IAuthService
{
    Task<TokenDto?> Login(LoginDto loginDto);
}
