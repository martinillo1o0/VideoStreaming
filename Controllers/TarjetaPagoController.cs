using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "CuentaPrincipal")]
public class TarjetaPagoController : ControllerBase
{
    private readonly IValidator<TarjetaPagoInsertDto> _insertValidator;
    private readonly IValidator<TarjetaPagoUpdateDto> _updateValidator;
    private readonly ICommonService<TarjetaPagoDto, TarjetaPagoInsertDto, TarjetaPagoUpdateDto> _tarjetaPagoService;

    public TarjetaPagoController(
        IValidator<TarjetaPagoInsertDto> insertValidator,
        IValidator<TarjetaPagoUpdateDto> updateValidator,
        [FromKeyedServices("tarjetaPagoService")] ICommonService<TarjetaPagoDto, TarjetaPagoInsertDto, TarjetaPagoUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _tarjetaPagoService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TarjetaPagoDto>>> Get() =>
        Ok(await _tarjetaPagoService.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<TarjetaPagoDto>> GetById(int id)
    {
        var dto = await _tarjetaPagoService.GetById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]

    public async Task<ActionResult<TarjetaPagoDto>> Add(TarjetaPagoInsertDto insertDto)
    {
        var validationResult = await _insertValidator.ValidateAsync(insertDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _tarjetaPagoService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]

    public async Task<ActionResult<TarjetaPagoDto>> Update(int id, TarjetaPagoUpdateDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _tarjetaPagoService.Update(id, updateDto);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id}")]

    public async Task<ActionResult<TarjetaPagoDto>> Delete(int id)
    {
        var dto = await _tarjetaPagoService.Delete(id);
        return dto == null ? NotFound() : Ok(dto);
    }
}
