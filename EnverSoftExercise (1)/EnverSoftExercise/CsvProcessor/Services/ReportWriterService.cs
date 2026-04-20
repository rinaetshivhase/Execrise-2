namespace CsvProcessor.Services;

/// <summary>
/// Writes a sequence of lines to a UTF-8 text file, creating any missing
/// parent directories automatically.
/// </summary>
public class ReportWriterService
{
    public void Write(string filePath, IReadOnlyList<string> lines)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllLines(filePath, lines);
    }
}
