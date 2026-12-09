using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class VideoController : ControllerBase
{
    private readonly IValidator<VideoInsertDto> _insertValidator;
    private readonly IValidator<VideoUpdateDto> _updateValidator;
    private readonly ICommonService<VideoDto, VideoInsertDto, VideoUpdateDto> _videoService;

    public VideoController(
        IValidator<VideoInsertDto> insertValidator,
        IValidator<VideoUpdateDto> updateValidator,
        [FromKeyedServices("videoService")] ICommonService<VideoDto, VideoInsertDto, VideoUpdateDto> service)
    {
        _insertValidator = insertValidator;
        _updateValidator = updateValidator;
        _videoService = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<VideoDto>>> Get() =>
        Ok(await _videoService.Get());

    [HttpGet("{id}")]
    public async Task<ActionResult<VideoDto>> GetById(int id)
    {
        var dto = await _videoService.GetById(id);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    [Authorize(Policy = "CuentaPrincipal")]
    public async Task<ActionResult<VideoDto>> Add(VideoInsertDto insertDto)
    {
        var validationResult = await _insertValidator.ValidateAsync(insertDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _videoService.Add(insertDto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "CuentaPrincipal")]
    public async Task<ActionResult<VideoDto>> Update(int id, VideoUpdateDto updateDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateDto);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors.Select(x => new { campo = x.PropertyName, mensaje = x.ErrorMessage }));
        var dto = await _videoService.Update(id, updateDto);
        return dto == null ? NotFound() : Ok(dto);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "CuentaPrincipal")]
    public async Task<ActionResult<VideoDto>> Delete(int id)
    {
        var dto = await _videoService.Delete(id);
        return dto == null ? NotFound() : Ok(dto);
    }
}
