using Backend.DTOs;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaisController : ControllerBase
{
    private readonly IPaisService _paisService;
    public PaisController(IPaisService paisService) => _paisService = paisService;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaisDto>>> Get()
    {
        try
        {
            return Ok(await _paisService.Get());
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new { mensaje = "No fue posible consultar la API de países." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(502, new { mensaje = "La API de países no respondió a tiempo." });
        }
        catch (System.Text.Json.JsonException)
        {
            return StatusCode(502, new { mensaje = "Respuesta externa inválida." });
        }
    }
}
