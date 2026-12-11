using CSharpDB_AT.Models;

namespace CSharpDB_AT.Services;

public class PacoteTuristicoCatalogService
{
    private readonly List<PacoteTuristico> _pacotes =
    [
        new()
        {
            Id = 1,
            Titulo = "Fernando de Noronha",
            CapacidadeMaxima = 10
        },
        new()
        {
            Id = 2,
            Titulo = "Gramado",
            CapacidadeMaxima = 20
        },
        new()
        {
            Id = 3,
            Titulo = "Bonito",
            CapacidadeMaxima = 15
        }
    ];

    public PacoteTuristico? GetById(int id)
    {
        return _pacotes.FirstOrDefault(pacote => pacote.Id == id);
    }
}