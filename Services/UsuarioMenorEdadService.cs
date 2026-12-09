using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class UsuarioMenorEdadService : ICommonService<UsuarioMenorEdadDto, UsuarioMenorEdadInsertDto, UsuarioMenorEdadUpdateDto>
{
    private readonly IRepository<UsuarioMenorEdad> _repository;
    private readonly SesionService _sesion;
    private readonly IRepository<Usuario> _usuarios;

    public UsuarioMenorEdadService(IRepository<UsuarioMenorEdad> repository, SesionService sesion, IRepository<Usuario> usuarios)
    {
        _repository = repository;
        _sesion = sesion;
        _usuarios = usuarios;
    }

    public async Task<IEnumerable<UsuarioMenorEdadDto>> Get()
    {
        var entities = await _repository.Get();
        var dtos = new List<UsuarioMenorEdadDto>();
        foreach (var entity in entities)
        {
            if (entity.UsuarioId == _sesion.UsuarioId)
                dtos.Add(Map(entity));
        }
        return dtos;
    }

    public async Task<UsuarioMenorEdadDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        return Map(entity);
    }

    public async Task<UsuarioMenorEdadDto> Add(UsuarioMenorEdadInsertDto insertDto)
    {
        if (insertDto.UsuarioId != _sesion.UsuarioId)
            throw new ArgumentException("El propietario debe ser su cuenta.");
        var usuario = await _usuarios.GetById(insertDto.UsuarioId);
        if (usuario == null || !Edad.EsMayor(usuario.FechaNacimiento))
            throw new ArgumentException("Solo un adulto puede registrar perfiles menores.");
        var entity = new UsuarioMenorEdad();
        entity.Nombre = insertDto.Nombre;
        entity.Apellidos = insertDto.Apellidos;
        entity.FechaCumpleanos = insertDto.FechaCumpleanos;
        entity.UsuarioId = insertDto.UsuarioId;
        await _repository.Add(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<UsuarioMenorEdadDto?> Update(int id, UsuarioMenorEdadUpdateDto updateDto)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        if (updateDto.UsuarioId != entity.UsuarioId)
            throw new ArgumentException("No puede cambiar el propietario.");
        entity.Nombre = updateDto.Nombre;
        entity.Apellidos = updateDto.Apellidos;
        entity.FechaCumpleanos = updateDto.FechaCumpleanos;
        entity.UsuarioId = updateDto.UsuarioId;
        _repository.Update(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<UsuarioMenorEdadDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        var dto = Map(entity);
        _repository.Delete(entity);
        await _repository.save();
        return dto;
    }

    private static UsuarioMenorEdadDto Map(UsuarioMenorEdad entity) => new UsuarioMenorEdadDto
    {
            Id = entity.UsuarioMenorEdadId,
            Nombre = entity.Nombre,
            Apellidos = entity.Apellidos,
            FechaCumpleanos = entity.FechaCumpleanos,
            UsuarioId = entity.UsuarioId
    };
}
