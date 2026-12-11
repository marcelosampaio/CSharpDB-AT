using CSharpDB_AT.Models;
using CSharpDB_AT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Packages;

public class PacoteTuristicoDetailsModel : PageModel
{
    private readonly PacoteTuristicoCatalogService _catalogService;

    public PacoteTuristico? PacoteTuristico { get; private set; }

    public PacoteTuristicoDetailsModel(PacoteTuristicoCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public IActionResult OnGet(int id)
    {
        PacoteTuristico = _catalogService.GetById(id);

        if (PacoteTuristico is null)
        {
            return NotFound();
        }

        return Page();
    }
}