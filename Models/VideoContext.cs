using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class VideoContext : DbContext
{
    public VideoContext(DbContextOptions<VideoContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<CreadorContenido> CreadoresContenido => Set<CreadorContenido>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<TarjetaPago> TarjetasPago => Set<TarjetaPago>();
    public DbSet<UsuarioMenorEdad> UsuariosMenorEdad => Set<UsuarioMenorEdad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Correo).IsUnique();
        modelBuilder.Entity<CreadorContenido>()
            .HasOne(c => c.Usuario).WithOne(u => u.CreadorContenido)
            .HasForeignKey<CreadorContenido>(c => c.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Video>()
            .HasOne(v => v.CreadorContenido).WithMany(c => c.Videos)
            .HasForeignKey(v => v.CreadorContenidoId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<TarjetaPago>()
            .HasOne(t => t.Usuario).WithMany(u => u.TarjetasPago)
            .HasForeignKey(t => t.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UsuarioMenorEdad>()
            .HasOne(m => m.Usuario).WithMany(u => u.UsuariosMenorEdad)
            .HasForeignKey(m => m.UsuarioId).OnDelete(DeleteBehavior.Restrict);
    }
}
