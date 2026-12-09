using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class VideoService : ICommonService<VideoDto, VideoInsertDto, VideoUpdateDto>
{
    private readonly IRepository<Video> _repository;
    private readonly SesionService _sesion;
    private readonly IRepository<CreadorContenido> _creadores;
    private readonly IRepository<Usuario> _usuarios;
    private readonly IRepository<UsuarioMenorEdad> _menores;

    public VideoService(IRepository<Video> repository, SesionService sesion, IRepository<CreadorContenido> creadores, IRepository<Usuario> usuarios, IRepository<UsuarioMenorEdad> menores)
    {
        _repository = repository;
        _sesion = sesion;
        _creadores = creadores;
        _usuarios = usuarios;
        _menores = menores;
    }

    public async Task<IEnumerable<VideoDto>> Get()
    {
        var entities = await _repository.Get();
        var dtos = new List<VideoDto>();
        foreach (var entity in entities)
        {
            if (await PuedeVer(entity))
                dtos.Add(Map(entity));
        }
        return dtos;
    }

    public async Task<VideoDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(await PuedeVer(entity))) return null;
        return Map(entity);
    }

    public async Task<VideoDto> Add(VideoInsertDto insertDto)
    {
        if ((await _creadores.GetById(insertDto.CreadorContenidoId))?.UsuarioId != _sesion.UsuarioId)
            throw new ArgumentException("El creador no pertenece a su cuenta.");
        if (insertDto.MayorEdad == true && !await CuentaAdulta())
            throw new ArgumentException("Solo un adulto puede publicar contenido restringido.");
        var entity = new Video();
        entity.Titulo = insertDto.Titulo;
        entity.Descripcion = insertDto.Descripcion;
        entity.Imagen = insertDto.Imagen;
        entity.FechaSubida = DateTime.UtcNow;
        entity.MayorEdad = insertDto.MayorEdad!.Value;
        entity.CreadorContenidoId = insertDto.CreadorContenidoId;
        await _repository.Add(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<VideoDto?> Update(int id, VideoUpdateDto updateDto)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !((await _creadores.GetById(entity.CreadorContenidoId))?.UsuarioId == _sesion.UsuarioId)) return null;
        if (!await PuedeVer(entity)) return null;
        if (updateDto.MayorEdad == true && !await CuentaAdulta())
            throw new ArgumentException("Solo un adulto puede publicar contenido restringido.");
        if (updateDto.CreadorContenidoId != entity.CreadorContenidoId)
            throw new ArgumentException("No puede cambiar el creador del video.");
        entity.Titulo = updateDto.Titulo;
        entity.Descripcion = updateDto.Descripcion;
        entity.Imagen = updateDto.Imagen;
        entity.MayorEdad = updateDto.MayorEdad!.Value;
        entity.CreadorContenidoId = updateDto.CreadorContenidoId;
        _repository.Update(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<VideoDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !((await _creadores.GetById(entity.CreadorContenidoId))?.UsuarioId == _sesion.UsuarioId)) return null;
        if (!await PuedeVer(entity)) return null;
        var dto = Map(entity);
        _repository.Delete(entity);
        await _repository.save();
        return dto;
    }

    private async Task<bool> CuentaAdulta()
    {
        var usuario = await _usuarios.GetById(_sesion.UsuarioId);
        return usuario != null && Edad.EsMayor(usuario.FechaNacimiento);
    }

    private async Task<bool> PuedeVer(Video entity)
    {
        var usuario = await _usuarios.GetById(_sesion.UsuarioId);
        if (usuario == null) return false;
        if (_sesion.MenorId is int menorId)
        {
            var menor = await _menores.GetById(menorId);
            return menor != null && menor.UsuarioId == usuario.UsuarioId && !entity.MayorEdad;
        }
        return !entity.MayorEdad || Edad.EsMayor(usuario.FechaNacimiento);
    }

    private static VideoDto Map(Video entity) => new VideoDto
    {
            Id = entity.VideoId,
            Titulo = entity.Titulo,
            Descripcion = entity.Descripcion,
            Imagen = entity.Imagen,
            FechaSubida = entity.FechaSubida,
            MayorEdad = entity.MayorEdad,
            CreadorContenidoId = entity.CreadorContenidoId
    };
}
