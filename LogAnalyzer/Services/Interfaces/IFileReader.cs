namespace LogAnalyzer.Services.Interfaces;

/// <summary>
/// Interface for file reading operations.
/// Enables mocking for unit testing (no real file I/O in tests).
/// </summary>
public interface IFileReader
{
    /// <summary>
    /// Reads the entire file content asynchronously.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The file content, or null if file does not exist.</returns>
    Task<string?> ReadAllTextAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a file exists at the given path.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    /// <returns>True if file exists, false otherwise.</returns>
    bool Exists(string filePath);
}
