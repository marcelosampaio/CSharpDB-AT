using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CSharpDB_AT.Data;
using CSharpDB_AT.Models;
using Microsoft.AspNetCore.Authorization;


namespace CSharpDB_AT.Pages.Clients
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly CSharpDB_AT.Data.CSharpDBATContext _context;

        public CreateModel(CSharpDB_AT.Data.CSharpDBATContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Cliente Cliente { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Clientes.Add(Cliente);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
