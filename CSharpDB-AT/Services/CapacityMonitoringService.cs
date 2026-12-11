using CSharpDB_AT.Delegates;
using CSharpDB_AT.Models;

namespace CSharpDB_AT.Services;

public class CapacityMonitoringService
{
    public void SimulateCapacity()
    {
        var pacote = new PacoteTuristico
        {
            Id = 1,
            Titulo = "Fernando de Noronha",
            CapacidadeMaxima = 10
        };

        var reserva = new Reserva
        {
            Id = 1,
            PacoteTuristico = pacote
        };

        CapacityReachedDelegate logger = LogToConsole;

        reserva.CapacityReached += logger;

        reserva.CheckCapacity(11);
    }

    private void LogToConsole(string message)
    {
        Console.WriteLine(message);
    }
}