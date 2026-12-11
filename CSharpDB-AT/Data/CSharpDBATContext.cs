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
}