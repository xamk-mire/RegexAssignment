namespace LogAnalyzer.Implementations;

using LogAnalyzer.Services.Interfaces;

/// <summary>
/// Default implementation of ILogger that writes to the console.
/// </summary>
public class ConsoleLogger : ILogger
{
    /// <inheritdoc />
    public void Log(string message)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    /// <inheritdoc />
    public void LogError(string message, Exception ex)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ERROR: {message} - {ex.Message}");
    }
}
