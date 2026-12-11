using CSharpDB_AT.Delegates;

namespace CSharpDB_AT.Models;

public class Reserva
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public Cliente Cliente { get; set; } = null!;

    public int PacoteTuristicoId { get; set; }

    public PacoteTuristico PacoteTuristico { get; set; } = null!;

    public DateTime DataReserva { get; set; }

    public event CapacityReachedDelegate? CapacityReached;

    public void CheckCapacity(int quantidadeReservas)
    {
        if (quantidadeReservas > PacoteTuristico.CapacidadeMaxima)
        {
            CapacityReached?.Invoke(
                $"ALERTA: O pacote '{PacoteTuristico.Titulo}' ultrapassou a capacidade máxima de {PacoteTuristico.CapacidadeMaxima} reservas. Total atual: {quantidadeReservas}.");
        }
    }
}