using Backend.DTOs;

namespace Backend.Services;

public interface IPaisService
{
    Task<IEnumerable<PaisDto>> Get();
}
