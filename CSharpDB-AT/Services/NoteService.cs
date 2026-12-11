namespace CSharpDB_AT.Services;

public class NoteService
{
    private readonly IWebHostEnvironment _environment;

    public NoteService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string CreateNote(string content)
    {
        var directory = GetNotesDirectory();
        var fileName = $"{Guid.NewGuid():N}.txt";
        var filePath = Path.Combine(directory, fileName);

        File.WriteAllText(filePath, content);

        return fileName;
    }

    public IReadOnlyList<string> GetNotes()
    {
        var directory = GetNotesDirectory();

        return Directory.GetFiles(directory, "*.txt")
            .Select(Path.GetFileName)
            .Where(fileName => fileName is not null)
            .Cast<string>()
            .OrderBy(fileName => fileName)
            .ToList();
    }

    public string? ReadNote(string fileName)
    {
        if (!Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "N",
                out _)
            || !string.Equals(
                Path.GetExtension(fileName),
                ".txt",
                StringComparison.OrdinalIgnoreCase)
            || !string.Equals(
                Path.GetFileName(fileName),
                fileName,
                StringComparison.Ordinal))
        {
            return null;
        }

        var filePath = Path.Combine(GetNotesDirectory(), fileName);

        return File.Exists(filePath)
            ? File.ReadAllText(filePath)
            : null;
    }

    private string GetNotesDirectory()
    {
        var directory = Path.Combine(
            _environment.WebRootPath,
            "files");

        Directory.CreateDirectory(directory);

        return directory;
    }
}