using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "CuentaPrincipal")]
public class UsuarioController : ControllerBase
{
    private readonly IValidator<UsuarioInsertDto> _insertValidator;
    private readonly IValidator<UsuarioUpdateDto> _updateValidator;
    private readonly ICommonService<UsuarioDto, UsuarioInsertDto, UsuarioUpdateDto> _usuarioService;

    public UsuarioController(
        IValidator<UsuarioInsertDto> insertValidator,
        IValidator<UsuarioUpdateDto> updateValidator,
        [FromKeyedServices("usuarioService")] ICommonService<UsuarioDto, UsuarioInsertDto, UsuarioUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _usuarioService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> Get() =>
        Ok(await _usuarioService.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<UsuarioDto>> GetById(int id)
    {
        var dto = await _usuarioService.GetById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<UsuarioDto>> Add(UsuarioInsertDto insertDto)
    {
        var validationResult = await _insertValidator.ValidateAsync(insertDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _usuarioService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]

    public async Task<ActionResult<UsuarioDto>> Update(int id, UsuarioUpdateDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _usuarioService.Update(id, updateDto);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id}")]

    public async Task<ActionResult<UsuarioDto>> Delete(int id)
    {
        var dto = await _usuarioService.Delete(id);
        return dto == null ? NotFound() : Ok(dto);
    }
}
