using CsvProcessor.Models;

namespace CsvProcessor.Services;

/// <summary>
/// Parses a CSV file into a list of <see cref="Person"/> records.
/// Expects a header row with columns: FirstName, LastName, Address, PhoneNumber
/// (case-insensitive, any column order).
/// </summary>
public class CsvParserService
{
    /// <summary>Reads and parses the CSV at <paramref name="filePath"/>.</summary>
    /// <exception cref="FileNotFoundException">File does not exist.</exception>
    /// <exception cref="InvalidDataException">Header is missing or a required column is absent.</exception>
    public IReadOnlyList<Person> Parse(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"CSV file not found: {filePath}");

        var lines = File.ReadAllLines(filePath)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToList();

        if (lines.Count < 2)
            throw new InvalidDataException(
                "CSV file must contain a header row and at least one data row.");

        var headers     = SplitLine(lines[0]);
        var columnIndex = BuildColumnIndex(headers);
        var people      = new List<Person>();

        for (int i = 1; i < lines.Count; i++)
        {
            var fields = SplitLine(lines[i]);

            // Skip rows that don't have enough columns to satisfy the header
            if (fields.Length < headers.Length)
                continue;

            people.Add(new Person
            {
                FirstName   = GetField(fields, columnIndex, "firstname"),
                LastName    = GetField(fields, columnIndex, "lastname"),
                Address     = GetField(fields, columnIndex, "address"),
                PhoneNumber = GetField(fields, columnIndex, "phonenumber")
            });
        }

        return people.AsReadOnly();
    }

    // ------------------------------------------------------------------ helpers

    /// <summary>
    /// Splits a CSV line on commas, respecting double-quoted fields that may
    /// contain embedded commas.
    /// </summary>
    public string[] SplitLine(string line)
    {
        var fields  = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString().Trim());
        return fields.ToArray();
    }

    private static Dictionary<string, int> BuildColumnIndex(string[] headers)
    {
        var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < headers.Length; i++)
            index[headers[i].Trim()] = i;

        foreach (var required in new[] { "firstname", "lastname", "address", "phonenumber" })
        {
            if (!index.ContainsKey(required))
                throw new InvalidDataException(
                    $"Required column '{required}' not found in CSV header.");
        }

        return index;
    }

    private static string GetField(string[] fields, Dictionary<string, int> index, string column)
    {
        int i = index[column];
        return i < fields.Length ? fields[i].Trim() : string.Empty;
    }
}
