using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository;

public class VideoRepository : IRepository<Video>
{
    private readonly VideoContext _context;
    public VideoRepository(VideoContext context)
    {
        _context = context;
    }

    public async Task Add(Video entity) =>
        await _context.Videos.AddAsync(entity);

    public void Delete(Video entity) =>
        _context.Videos.Remove(entity);

    public async Task<IEnumerable<Video>> Get() =>
        await _context.Videos.ToListAsync();

    public async Task<Video?> GetById(int id) =>
        await _context.Videos.FindAsync(id);

    public async Task save() =>
        await _context.SaveChangesAsync();

    public void Update(Video entity)
    {
        _context.Videos.Attach(entity);
        _context.Videos.Entry(entity).State = EntityState.Modified;
    }
}
