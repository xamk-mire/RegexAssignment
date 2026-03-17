namespace LogAnalyzer.Models;

/// <summary>
/// Represents a single parsed log entry.
/// Log format: [YYYY-MM-DD HH:mm:ss] LEVEL: Message
/// Example: [2025-03-17 14:30:00] ERROR: Connection timeout
/// </summary>
public class LogEntry
{
    /// <summary>
    /// The timestamp from the log line.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// The log level (e.g., INFO, WARNING, ERROR, DEBUG).
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// The log message content.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The original raw line from the log file.
    /// </summary>
    public string RawLine { get; set; } = string.Empty;
}
