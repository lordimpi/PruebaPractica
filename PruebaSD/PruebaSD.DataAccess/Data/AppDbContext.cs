using Microsoft.EntityFrameworkCore;
using PruebaSD.Common.Entities;

namespace PruebaSD.DataAccess.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CfgUsurios(modelBuilder);
    }

    public DbSet<UsuarioEntity> Usuarios { get; set; }

    private void CfgUsurios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioEntity>(entity =>
        {
            entity.ToTable("Usuarios");

            entity.HasKey(e => e.UsuId);

            entity.Property(e => e.UsuId)
                  .HasColumnName("UsuId")
                  .ValueGeneratedOnAdd();

            entity.Property(e => e.Nombre)
                  .HasColumnName("Nombre")
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(e => e.Apellido)
                  .HasColumnName("Apellido")
                  .IsRequired()
                  .HasMaxLength(200);
        });
    }
}