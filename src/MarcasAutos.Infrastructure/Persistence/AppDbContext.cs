using MarcasAutos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarcasAutos.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<MarcaAuto> MarcasAutos => Set<MarcaAuto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var marcaAuto = modelBuilder.Entity<MarcaAuto>();

        marcaAuto.ToTable("MarcasAutos");
        marcaAuto.HasKey(marca => marca.Id);
        marcaAuto.Property(marca => marca.Nombre)
            .HasMaxLength(100)
            .IsRequired();
        marcaAuto.HasIndex(marca => marca.Nombre)
            .IsUnique();

        marcaAuto.HasData(
            new MarcaAuto(1, "Toyota"),
            new MarcaAuto(2, "Ford"),
            new MarcaAuto(3, "Volkswagen"));
    }
}
