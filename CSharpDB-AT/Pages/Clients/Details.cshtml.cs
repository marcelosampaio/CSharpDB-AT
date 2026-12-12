using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CSharpDB_AT.Data;
using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Authorization;

namespace CSharpDB_AT.Pages.Clients;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly CSharpDBATContext _context;

    public DetailsModel(CSharpDBATContext context)
    {
        _context = context;
    }

    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .Include(cliente => cliente.Reservas)
            .ThenInclude(reserva => reserva.PacoteTuristico)
            .FirstOrDefaultAsync(cliente => cliente.Id == id);

        if (cliente == null)
        {
            return NotFound();
        }

        Cliente = cliente;

        return Page();
    }
}