using CSharpDB_AT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Logs;

public class IndexModel : PageModel
{
    private readonly LoggingService _loggingService;

    public IndexModel(LoggingService loggingService)
    {
        _loggingService = loggingService;
    }

    public IReadOnlyList<string> Logs => _loggingService.Logs;

    public void OnPost()
    {
        _loggingService.Log("Reserva criada com sucesso.");
    }
}