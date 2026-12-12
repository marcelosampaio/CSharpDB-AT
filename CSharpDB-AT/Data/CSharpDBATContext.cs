using CSharpDB_AT.Models;
using Microsoft.EntityFrameworkCore;

namespace CSharpDB_AT.Data;

public class CSharpDBATContext : DbContext
{
    public CSharpDBATContext(DbContextOptions<CSharpDBATContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Destino> Destinos => Set<Destino>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Cliente>()
            .HasQueryFilter(cliente => cliente.DeletedAt == null);

        modelBuilder.Entity<Reserva>()
            .HasOne(reserva => reserva.Cliente)
            .WithMany(cliente => cliente.Reservas)
            .HasForeignKey(reserva => reserva.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasOne(reserva => reserva.PacoteTuristico)
            .WithMany(pacote => pacote.Reservas)
            .HasForeignKey(reserva => reserva.PacoteTuristicoId);

        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(pacote => pacote.Destinos)
            .WithMany(destino => destino.PacotesTuristicos);
    }
}