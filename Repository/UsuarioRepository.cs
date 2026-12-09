using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class UsuarioRepository : IRepository<Usuario>
{
    private readonly VideoContext _context;
    public UsuarioRepository(VideoContext context)
    {
        _context = context;
    }

    public async Task Add(Usuario entity) =>
        await _context.Usuarios.AddAsync(entity);

    public void Delete(Usuario entity) =>
        _context.Usuarios.Remove(entity);

    public async Task<IEnumerable<Usuario>> Get() =>
        await _context.Usuarios.ToListAsync();

    public async Task<Usuario?> GetById(int id) =>
        await _context.Usuarios.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(Usuario entity)
    {
        _context.Usuarios.Attach(entity);
        _context.Usuarios.Entry(entity).State = EntityState.Modified;
    }
}
