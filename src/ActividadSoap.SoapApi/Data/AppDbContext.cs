using ActividadSoap.SoapApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ActividadSoap.SoapApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TipoProducto> TiposProducto => Set<TipoProducto>();
    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TipoProducto>(entity =>
        {
            entity.ToTable("tipo_producto");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Tipo).HasColumnName("tipo").HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("producto");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdTipo).HasColumnName("id_tipo").IsRequired();
            entity.Property(e => e.Descripcion).HasColumnName("descripcion").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Valor).HasColumnName("valor").IsRequired();
            entity.Property(e => e.Costo).HasColumnName("costo").IsRequired();

            entity.HasOne(d => d.TipoProducto)
                .WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdTipo)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
