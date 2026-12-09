using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using Microsoft.AspNetCore.Identity;

namespace Backend.Services;

public class UsuarioService : ICommonService<UsuarioDto, UsuarioInsertDto, UsuarioUpdateDto>
{
    private readonly IRepository<Usuario> _repository;
    private readonly SesionService _sesion;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioService(IRepository<Usuario> repository, SesionService sesion, IPasswordHasher<Usuario> passwordHasher)
    {
        _repository = repository;
        _sesion = sesion;
        _passwordHasher = passwordHasher;
    }

    public async Task<IEnumerable<UsuarioDto>> Get()
    {
        var entities = await _repository.Get();
        var dtos = new List<UsuarioDto>();
        foreach (var entity in entities)
        {
            if (entity.UsuarioId == _sesion.UsuarioId)
                dtos.Add(Map(entity));
        }
        return dtos;
    }

    public async Task<UsuarioDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        return Map(entity);
    }

    public async Task<UsuarioDto> Add(UsuarioInsertDto insertDto)
    {
        if ((await _repository.Get()).Any(u => u.Correo == insertDto.Correo.Trim().ToLowerInvariant()))
            throw new ArgumentException("El correo ya está registrado.");
        var entity = new Usuario();
        entity.Nombres = insertDto.Nombres;
        entity.Apellidos = insertDto.Apellidos;
        entity.FechaNacimiento = insertDto.FechaNacimiento;
        entity.Correo = insertDto.Correo.Trim().ToLowerInvariant();
        entity.ContrasenaHash = _passwordHasher.HashPassword(entity, insertDto.Contrasena);
        entity.Ubicacion = insertDto.Ubicacion;
        await _repository.Add(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<UsuarioDto?> Update(int id, UsuarioUpdateDto updateDto)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        if ((await _repository.Get()).Any(u => u.UsuarioId != id && u.Correo == updateDto.Correo.Trim().ToLowerInvariant()))
            throw new ArgumentException("El correo ya está registrado.");
        if (entity.FechaNacimiento != updateDto.FechaNacimiento)
            throw new ArgumentException("La fecha de nacimiento no puede modificarse desde este endpoint.");
        entity.Nombres = updateDto.Nombres;
        entity.Apellidos = updateDto.Apellidos;
        entity.FechaNacimiento = updateDto.FechaNacimiento;
        entity.Correo = updateDto.Correo.Trim().ToLowerInvariant();
        entity.ContrasenaHash = _passwordHasher.HashPassword(entity, updateDto.Contrasena);
        entity.Ubicacion = updateDto.Ubicacion;
        _repository.Update(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<UsuarioDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        var dto = Map(entity);
        _repository.Delete(entity);
        await _repository.save();
        return dto;
    }

    private static UsuarioDto Map(Usuario entity) => new UsuarioDto
    {
            Id = entity.UsuarioId,
            Nombres = entity.Nombres,
            Apellidos = entity.Apellidos,
            FechaNacimiento = entity.FechaNacimiento,
            Correo = entity.Correo,
            Ubicacion = entity.Ubicacion
    };
}
