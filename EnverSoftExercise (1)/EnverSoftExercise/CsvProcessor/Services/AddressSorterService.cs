using CsvProcessor.Models;

namespace CsvProcessor.Services;

/// <summary>
/// Sorts a collection of addresses alphabetically by their street name.
///
/// The street name is everything after the leading house number.
/// e.g.  "102 Long Lane"  →  sort key "Long Lane"
///       "8 Crimson Rd"   →  sort key "Crimson Rd"
///
/// If an address has no leading number the full string is used as the sort key.
/// </summary>
public class AddressSorterService
{
    public IReadOnlyList<string> GetSortedAddresses(IReadOnlyList<Person> people)
    {
        var sorted = people
            .Select(p => p.Address.Trim())
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .OrderBy(ExtractStreetName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return sorted.AsReadOnly();
    }

    /// <summary>
    /// Returns the street-name portion used for sorting.
    /// Public so it can be tested directly.
    /// </summary>
    public string ExtractStreetName(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return address ?? string.Empty;

        var parts = address.TrimStart()
                           .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);

        // First token is a house number → sort by everything after it
        if (parts.Length == 2 && int.TryParse(parts[0], out _))
            return parts[1].Trim();

        return address.Trim();
    }
}
