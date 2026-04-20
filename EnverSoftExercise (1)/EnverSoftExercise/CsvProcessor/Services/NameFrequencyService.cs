using CsvProcessor.Models;

namespace CsvProcessor.Services;

/// <summary>
/// Builds a combined name-frequency report from the first and last names of a
/// collection of <see cref="Person"/> records.
///
/// Sorting rules (per spec):
///   1. Frequency descending
///   2. Name alphabetically ascending (case-insensitive)
///
/// Output format per line:  {Name},{Count}
/// </summary>
public class NameFrequencyService
{
    public IReadOnlyList<string> GetFrequencyReport(IReadOnlyList<Person> people)
    {
        var allNames = people.Select(p => p.FirstName)
                             .Concat(people.Select(p => p.LastName))
                             .Where(n => !string.IsNullOrWhiteSpace(n));

        var report = allNames
            .GroupBy(n => n, StringComparer.OrdinalIgnoreCase)
            .Select(g => (Name: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .Select(x => $"{x.Name},{x.Count}")
            .ToList();

        return report.AsReadOnly();
    }
}
