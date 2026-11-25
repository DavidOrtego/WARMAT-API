using Microsoft.EntityFrameworkCore;
using WarmatApi.Models;

namespace WarmatApi.Data;

public class WarmatDbContext : DbContext
{
    public WarmatDbContext(DbContextOptions<WarmatDbContext> options) : base(options)
    {
        
    }

    public DbSet<Disciplina> Disciplinas {get;set;}
    public DbSet<Marca> Marcas {get;set;}
    public DbSet<Producto> Productos {get;set;}
    public DbSet<Cliente> Clientes {get;set;}
    public DbSet<Pedido> Pedidos {get;set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>()
            .Property(p => p.Precio)
            .HasPrecision(10, 2);
        
        modelBuilder.Entity<Pedido>()
            .Property(p => p.Total)
            .HasPrecision(10, 2);
        
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Disciplina)
            .WithMany(d => d.Productos)
            .HasForeignKey(p => p.DisciplinaId)
            .OnDelete(DeleteBehavior.Restrict);
            
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Marca)
            .WithMany(m => m.Productos)
            .HasForeignKey(p => p.MarcaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Cliente)
            .WithMany(c => c.Pedidos)
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Producto)
            .WithMany(pr => pr.Pedidos)
            .HasForeignKey(p => p.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}