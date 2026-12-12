using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CSharpDB_AT.Data;
using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Authorization;

namespace CSharpDB_AT.Pages.Clients;

[Authorize]

public class IndexModel : PageModel
{
    private readonly CSharpDBATContext _context;

    public IndexModel(CSharpDBATContext context)
    {
        _context = context;
    }

    public IList<Cliente> Clientes { get; set; } = [];

    public async Task OnGetAsync()
    {
        Clientes = await _context.Clientes
            .Include(cliente => cliente.Reservas)
            .ThenInclude(reserva => reserva.PacoteTuristico)
            .OrderBy(cliente => cliente.Nome)
            .ToListAsync();
    }
}