using System.ComponentModel.DataAnnotations;
using CSharpDB_AT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Notes;

public class ViewNotesModel : PageModel
{
    private readonly NoteService _noteService;

    public ViewNotesModel(NoteService noteService)
    {
        _noteService = noteService;
    }

    [BindProperty]
    [Required(ErrorMessage = "Informe o conteúdo da anotação.")]
    public string NoteContent { get; set; } = string.Empty;

    public IReadOnlyList<string> Notes { get; private set; } = [];

    public string? SelectedFileName { get; private set; }

    public string? SelectedNoteContent { get; private set; }

    public string? SuccessMessage { get; private set; }

    public void OnGet()
    {
        LoadNotes();
    }

    public IActionResult OnPostCreate()
    {
        if (!ModelState.IsValid)
        {
            LoadNotes();
            return Page();
        }

        _noteService.CreateNote(NoteContent);

        NoteContent = string.Empty;
        SuccessMessage = "Anotação salva com sucesso.";

        LoadNotes();

        return Page();
    }

    public IActionResult OnPostRead(string fileName)
    {
        LoadNotes();

        SelectedNoteContent = _noteService.ReadNote(fileName);

        if (SelectedNoteContent is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Não foi possível localizar a anotação selecionada.");

            return Page();
        }

        SelectedFileName = fileName;

        return Page();
    }

    private void LoadNotes()
    {
        Notes = _noteService.GetNotes();
    }
}