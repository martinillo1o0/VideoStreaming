using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<Usuario> _usuarios;
    private readonly IRepository<UsuarioMenorEdad> _menores;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly IConfiguration _configuration;
    public AuthService(IRepository<Usuario> usuarios, IRepository<UsuarioMenorEdad> menores, IPasswordHasher<Usuario> hasher, IConfiguration configuration)
    {
        _usuarios = usuarios;
        _menores = menores;
        _hasher = hasher;
        _configuration = configuration;
    }

    public async Task<TokenDto?> Login(LoginDto loginDto)
    {
        var usuario = (await _usuarios.Get()).FirstOrDefault(u => u.Correo == loginDto.Correo.Trim().ToLowerInvariant());
        if (usuario == null || _hasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, loginDto.Contrasena) == PasswordVerificationResult.Failed)
            return null;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
            new("tipo", loginDto.MenorId.HasValue ? "menor" : "principal")
        };
        if (loginDto.MenorId is int menorId)
        {
            var menor = await _menores.GetById(menorId);
            if (menor == null || menor.UsuarioId != usuario.UsuarioId || !Edad.EsMayor(usuario.FechaNacimiento))
                return null;
            claims.Add(new Claim("menorId", menorId.ToString()));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:ExpirationMinutes")),
            signingCredentials: credentials);
        return new TokenDto { Token = new JwtSecurityTokenHandler().WriteToken(token) };
    }
}
