using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class CreadorContenidoRepository : IRepository<CreadorContenido>
{
    private readonly VideoContext _context;
    public CreadorContenidoRepository(VideoContext context)
    {
        _context = context;
    }

    public async Task Add(CreadorContenido entity) =>
        await _context.CreadoresContenido.AddAsync(entity);

    public void Delete(CreadorContenido entity) =>
        _context.CreadoresContenido.Remove(entity);

    public async Task<IEnumerable<CreadorContenido>> Get() =>
        await _context.CreadoresContenido.ToListAsync();

    public async Task<CreadorContenido?> GetById(int id) =>
        await _context.CreadoresContenido.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(CreadorContenido entity)
    {
        _context.CreadoresContenido.Attach(entity);
        _context.CreadoresContenido.Entry(entity).State = EntityState.Modified;
    }
}
