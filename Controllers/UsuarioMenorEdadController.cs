using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "CuentaPrincipal")]
public class UsuarioMenorEdadController : ControllerBase
{
    private readonly IValidator<UsuarioMenorEdadInsertDto> _insertValidator;
    private readonly IValidator<UsuarioMenorEdadUpdateDto> _updateValidator;
    private readonly ICommonService<UsuarioMenorEdadDto, UsuarioMenorEdadInsertDto, UsuarioMenorEdadUpdateDto> _usuarioMenorEdadService;

    public UsuarioMenorEdadController(
        IValidator<UsuarioMenorEdadInsertDto> insertValidator,
        IValidator<UsuarioMenorEdadUpdateDto> updateValidator,
        [FromKeyedServices("usuarioMenorEdadService")] ICommonService<UsuarioMenorEdadDto, UsuarioMenorEdadInsertDto, UsuarioMenorEdadUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _usuarioMenorEdadService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioMenorEdadDto>>> Get() =>
        Ok(await _usuarioMenorEdadService.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioMenorEdadDto>> GetById(int id)
    {
        var dto = await _usuarioMenorEdadService.GetById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]

    public async Task<ActionResult<UsuarioMenorEdadDto>> Add(UsuarioMenorEdadInsertDto insertDto)
    {
        var validationResult = await _insertValidator.ValidateAsync(insertDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _usuarioMenorEdadService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]

    public async Task<ActionResult<UsuarioMenorEdadDto>> Update(int id, UsuarioMenorEdadUpdateDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _usuarioMenorEdadService.Update(id, updateDto);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id}")]

    public async Task<ActionResult<UsuarioMenorEdadDto>> Delete(int id)
    {
        var dto = await _usuarioMenorEdadService.Delete(id);
        return dto == null ? NotFound() : Ok(dto);
    }
}
