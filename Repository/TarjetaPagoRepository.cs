using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class TarjetaPagoRepository : IRepository<TarjetaPago>
{
    private readonly VideoContext _context;
    public TarjetaPagoRepository(VideoContext context)
    {
        _context = context;
    }

    public async Task Add(TarjetaPago entity) =>
        await _context.TarjetasPago.AddAsync(entity);

    public void Delete(TarjetaPago entity) =>
        _context.TarjetasPago.Remove(entity);

    public async Task<IEnumerable<TarjetaPago>> Get() =>
        await _context.TarjetasPago.ToListAsync();

    public async Task<TarjetaPago?> GetById(int id) =>
        await _context.TarjetasPago.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(TarjetaPago entity)
    {
        _context.TarjetasPago.Attach(entity);
        _context.TarjetasPago.Entry(entity).State = EntityState.Modified;
    }
}
