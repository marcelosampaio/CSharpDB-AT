using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Packages;

public class CreatePacoteTuristicoModel : PageModel
{
    [BindProperty]
    public PacoteTuristico PacoteTuristico { get; set; } = new();

    public string? SuccessMessage { get; private set; }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        SuccessMessage = "Pacote turístico cadastrado com sucesso.";
    }
}