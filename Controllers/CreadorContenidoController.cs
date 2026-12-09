using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "CuentaPrincipal")]
public class CreadorContenidoController : ControllerBase
{
    private readonly IValidator<CreadorContenidoInsertDto> _insertValidator;
    private readonly IValidator<CreadorContenidoUpdateDto> _updateValidator;
    private readonly ICommonService<CreadorContenidoDto, CreadorContenidoInsertDto, CreadorContenidoUpdateDto> _creadorContenidoService;

    public CreadorContenidoController(
        IValidator<CreadorContenidoInsertDto> insertValidator,
        IValidator<CreadorContenidoUpdateDto> updateValidator,
        [FromKeyedServices("creadorContenidoService")] ICommonService<CreadorContenidoDto, CreadorContenidoInsertDto, CreadorContenidoUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _creadorContenidoService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CreadorContenidoDto>>> Get() =>
        Ok(await _creadorContenidoService.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<CreadorContenidoDto>> GetById(int id)
    {
        var dto = await _creadorContenidoService.GetById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]

    public async Task<ActionResult<CreadorContenidoDto>> Add(CreadorContenidoInsertDto insertDto)
    {
        var validationResult = await _insertValidator.ValidateAsync(insertDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _creadorContenidoService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]

    public async Task<ActionResult<CreadorContenidoDto>> Update(int id, CreadorContenidoUpdateDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _creadorContenidoService.Update(id, updateDto);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id}")]

    public async Task<ActionResult<CreadorContenidoDto>> Delete(int id)
    {
        var dto = await _creadorContenidoService.Delete(id);
        return dto == null ? NotFound() : Ok(dto);
    }
}
