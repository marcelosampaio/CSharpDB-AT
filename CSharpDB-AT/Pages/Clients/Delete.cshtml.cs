using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CSharpDB_AT.Data;
using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Authorization;

namespace CSharpDB_AT.Pages.Clients;


[Authorize]
public class DeleteModel : PageModel
{
    private readonly CSharpDBATContext _context;

    public DeleteModel(CSharpDBATContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(cliente => cliente.Id == id);

        if (cliente == null)
        {
            return NotFound();
        }

        Cliente = cliente;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(cliente => cliente.Id == id);

        if (cliente != null)
        {
            cliente.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}