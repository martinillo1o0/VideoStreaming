using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly IAuthService _authService;
    public AuthController(IValidator<LoginDto> loginValidator, IAuthService authService)
    {
        _loginValidator = loginValidator;
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenDto>> Login(LoginDto loginDto)
    {
        var validationResult = await _loginValidator.ValidateAsync(loginDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var token = await _authService.Login(loginDto);
        return token == null ? Unauthorized(new { mensaje = "Credenciales o perfil incorrectos" }) : Ok(token);
    }
}
