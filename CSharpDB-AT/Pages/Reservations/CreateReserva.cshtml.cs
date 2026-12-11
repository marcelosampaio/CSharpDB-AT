using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Reservations;

public class CreateReservaModel : PageModel
{
    [BindProperty]
    public Reserva Reserva { get; set; } = new()
    {
        PacoteTuristico = new PacoteTuristico()
    };

    public string? SuccessMessage { get; private set; }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        SuccessMessage = "Reserva cadastrada com sucesso.";
    }
}