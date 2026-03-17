namespace LogAnalyzer.Services.Interfaces;

/// <summary>
/// Interface for logging operations.
/// Enables mocking for unit testing (verify log calls without side effects).
/// </summary>
public interface ILogger
{
    /// <summary>
    /// Logs an informational message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    void Log(string message);

    /// <summary>
    /// Logs an error message with exception details.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="ex">The exception.</param>
    void LogError(string message, Exception ex);
}
