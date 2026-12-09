using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class UsuarioMenorEdadRepository : IRepository<UsuarioMenorEdad>
{
    private readonly VideoContext _context;
    public UsuarioMenorEdadRepository(VideoContext context)
    {
        _context = context;
    }

    public async Task Add(UsuarioMenorEdad entity) =>
        await _context.UsuariosMenorEdad.AddAsync(entity);

    public void Delete(UsuarioMenorEdad entity) =>
        _context.UsuariosMenorEdad.Remove(entity);

    public async Task<IEnumerable<UsuarioMenorEdad>> Get() =>
        await _context.UsuariosMenorEdad.ToListAsync();

    public async Task<UsuarioMenorEdad?> GetById(int id) =>
        await _context.UsuariosMenorEdad.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(UsuarioMenorEdad entity)
    {
        _context.UsuariosMenorEdad.Attach(entity);
        _context.UsuariosMenorEdad.Entry(entity).State = EntityState.Modified;
    }
}
