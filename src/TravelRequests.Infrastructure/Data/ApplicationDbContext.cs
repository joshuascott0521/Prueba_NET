using Microsoft.EntityFrameworkCore;
using TravelRequests.Domain.Entities;

namespace TravelRequests.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Usuario { get; set; }
    public DbSet<TravelRequest> SolicitudViaje { get; set; }
    public DbSet<PasswordResetCode> PasswordResetCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasMaxLength(50);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Correo).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Correo).IsUnique();
            entity.Property(e => e.Contrasena).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Rol).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<TravelRequest>(entity =>
        {
            entity.ToTable("SolicitudViaje");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CiudadOrigen).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CiudadDestino).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FechaIda).IsRequired();
            entity.Property(e => e.FechaRegreso).IsRequired();
            entity.Property(e => e.Estado).IsRequired().HasMaxLength(9);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.TravelRequests)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PasswordResetCode configuration
        modelBuilder.Entity<PasswordResetCode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(10);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
