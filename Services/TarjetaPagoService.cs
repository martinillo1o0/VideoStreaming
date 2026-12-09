using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class TarjetaPagoService : ICommonService<TarjetaPagoDto, TarjetaPagoInsertDto, TarjetaPagoUpdateDto>
{
    private readonly IRepository<TarjetaPago> _repository;
    private readonly SesionService _sesion;

    public TarjetaPagoService(IRepository<TarjetaPago> repository, SesionService sesion)
    {
        _repository = repository;
        _sesion = sesion;

    }

    public async Task<IEnumerable<TarjetaPagoDto>> Get()
    {
        var entities = await _repository.Get();
        var dtos = new List<TarjetaPagoDto>();
        foreach (var entity in entities)
        {
            if (entity.UsuarioId == _sesion.UsuarioId)
                dtos.Add(Map(entity));
        }
        return dtos;
    }

    public async Task<TarjetaPagoDto?> GetById(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        return Map(entity);
    }

    public async Task<TarjetaPagoDto> Add(TarjetaPagoInsertDto insertDto)
    {
        if (insertDto.UsuarioId != _sesion.UsuarioId)
            throw new ArgumentException("El propietario debe ser su cuenta.");
        var entity = new TarjetaPago();
        entity.NombreTitular = insertDto.NombreTitular;
        entity.NumeroTarjeta = insertDto.NumeroTarjeta;
        entity.TipoTarjeta = insertDto.TipoTarjeta;
        entity.UsuarioId = insertDto.UsuarioId;
        await _repository.Add(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<TarjetaPagoDto?> Update(int id, TarjetaPagoUpdateDto updateDto)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        if (updateDto.UsuarioId != entity.UsuarioId)
            throw new ArgumentException("No puede cambiar el propietario.");
        entity.NombreTitular = updateDto.NombreTitular;
        entity.NumeroTarjeta = updateDto.NumeroTarjeta;
        entity.TipoTarjeta = updateDto.TipoTarjeta;
        entity.UsuarioId = updateDto.UsuarioId;
        _repository.Update(entity);
        await _repository.save();
        return Map(entity);
    }

    public async Task<TarjetaPagoDto?> Delete(int id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null || !(entity.UsuarioId == _sesion.UsuarioId)) return null;
        var dto = Map(entity);
        _repository.Delete(entity);
        await _repository.save();
        return dto;
    }

    private static TarjetaPagoDto Map(TarjetaPago entity) => new TarjetaPagoDto
    {
            Id = entity.TarjetaPagoId,
            NombreTitular = entity.NombreTitular,
            NumeroTarjeta = entity.NumeroTarjeta,
            TipoTarjeta = entity.TipoTarjeta,
            UsuarioId = entity.UsuarioId
    };
}
