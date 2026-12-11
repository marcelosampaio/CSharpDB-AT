using CSharpDB_AT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Reservations;

public class IndexModel : PageModel
{
    private readonly ReservationService _reservationService;

    public IndexModel(ReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [BindProperty]
    public int? Dias { get; set; }

    [BindProperty]
    public decimal? PrecoDiaria { get; set; }

    public decimal? ValorTotal { get; private set; }

    public void OnPost()
    {
        if (!Dias.HasValue || Dias.Value <= 0)
        {
            ModelState.AddModelError(nameof(Dias), "Informe uma quantidade de dias maior que zero.");
        }

        if (!PrecoDiaria.HasValue || PrecoDiaria.Value <= 0)
        {
            ModelState.AddModelError(nameof(PrecoDiaria), "Informe um preço de diária maior que zero.");
        }

        if (!ModelState.IsValid)
        {
            return;
        }

        var precoEmCentavos = decimal.ToInt32(PrecoDiaria!.Value * 100m);

        ValorTotal = _reservationService.CalculateTotal(
            Dias!.Value,
            precoEmCentavos);
    }
}