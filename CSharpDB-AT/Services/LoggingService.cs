namespace CSharpDB_AT.Services;

public class LoggingService
{
    private readonly List<string> _logs = [];

    public IReadOnlyList<string> Logs => _logs;

    public void LogToConsole(string message)
    {
        Console.WriteLine(message);
    }

    public void LogToFile(string message)
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CSharpDB-AT",
            "Logs");

        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, "system.log");

        File.AppendAllText(filePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}");
    }

    public void LogToMemory(string message)
    {
        _logs.Add(message);
    }

    public void Log(string message)
    {
        Action<string> logger = LogToConsole;
        logger += LogToFile;
        logger += LogToMemory;

        logger(message);
    }
}