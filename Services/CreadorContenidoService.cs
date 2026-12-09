using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class CreadorContenidoService : ICommonService<CreadorContenidoDto, CreadorContenidoInsertDto, CreadorContenidoUpdateDto>
{
    private readonly IRepository<CreadorContenido> _repository;
    private readonly SesionService _sesion;
    private readonly IRepository<Usuario> _usuarios;

    public CreadorContenidoService(IRepository<CreadorContenido> repository, SesionService sesion, IRepository<Usuario> usuarios)
    {
        _repository = repository;
        _sesion = sesion;
        _usuarios = usuarios;
    }

    public async Task<IEnumerable<CreadorContenidoDto>> Get()
    {
        var entities = await _repository.Get();
        var dtos = new List<CreadorContenidoDto>();
        foreach (var entity in entities)
        {
            if (entity.UsuarioId == _sesion.UsuarioId)
                dtos.Add(await Map(entity));
        }
        return dtos;
    }

    public async Task<CreadorContenidoDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        return await Map(entity);
    }

    public async Task<CreadorContenidoDto> Add(CreadorContenidoInsertDto insertDto)
    {
        if (insertDto.UsuarioId != _sesion.UsuarioId)
            throw new ArgumentException("Solo puede crear su propio perfil.");
        if ((await _repository.Get()).Any(c => c.UsuarioId == insertDto.UsuarioId))
            throw new ArgumentException("El usuario ya tiene un perfil de creador.");
        var entity = new CreadorContenido();
        entity.UsuarioId = insertDto.UsuarioId;
        entity.Imagen = insertDto.Imagen;
        await _repository.Add(entity);
        await _repository.save();
        return await Map(entity);
    }

    public async Task<CreadorContenidoDto?> Update(int id, CreadorContenidoUpdateDto updateDto)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        if (updateDto.UsuarioId != entity.UsuarioId)
            throw new ArgumentException("No puede cambiar el propietario.");
        entity.UsuarioId = updateDto.UsuarioId;
        entity.Imagen = updateDto.Imagen;
        _repository.Update(entity);
        await _repository.save();
        return await Map(entity);
    }

    public async Task<CreadorContenidoDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        var dto = await Map(entity);
        _repository.Delete(entity);
        await _repository.save();
        return dto;
    }

    private async Task<CreadorContenidoDto> Map(CreadorContenido entity)
    {
        var usuario = await _usuarios.GetById(entity.UsuarioId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");
        return new CreadorContenidoDto
        {
            Id = entity.CreadorContenidoId,
            UsuarioId = entity.UsuarioId,
            Imagen = entity.Imagen,
            Nombre = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            FechaNacimiento = usuario.FechaNacimiento
        };
    }
}
