namespace LogAnalyzer.Implementations;

using LogAnalyzer.Services.Interfaces;

/// <summary>
/// Default implementation of IFileReader using the file system.
/// </summary>
public class FileReader : IFileReader
{
    /// <inheritdoc />
    public async Task<string?> ReadAllTextAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!Exists(filePath))
            return null;

        return await File.ReadAllTextAsync(filePath, cancellationToken);
    }

    /// <inheritdoc />
    public bool Exists(string filePath)
    {
        return File.Exists(filePath);
    }
}
