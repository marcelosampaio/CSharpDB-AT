using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Clients;

public class CreateClienteModel : PageModel
{
    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public string? SuccessMessage { get; private set; }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        SuccessMessage = "Cliente cadastrado com sucesso.";
    }
}