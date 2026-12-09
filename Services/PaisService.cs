using System.Text.Json;
using Backend.DTOs;

namespace Backend.Services;

public class PaisService : IPaisService
{
    private readonly HttpClient _httpClient;
    public PaisService(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<IEnumerable<PaisDto>> Get()
    {
        using var result = await _httpClient.GetAsync(_httpClient.BaseAddress);
        result.EnsureSuccessStatusCode();
        var body = await result.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<IEnumerable<PaisDto>>(body, options) ?? [];
    }
}
