using Microsoft.VisualStudio.TestTools.UnitTesting;
using CsvProcessor.Models;
using CsvProcessor.Services;

namespace CsvProcessor.Tests;

[TestClass]
public class NameFrequencyServiceTests
{
    private readonly NameFrequencyService _sut = new();


    [TestMethod]
    public void GetFrequencyReport_ExerciseData_MatchesExpectedOutput()
    {
        var people = BuildExercisePeople();
        var report = _sut.GetFrequencyReport(people);

        var expected = new[]
        {
            "Brown,2",
            "Clive,2",
            "Graham,2",
            "Howe,2",
            "James,2",
            "Owen,2",
            "Smith,2",
            "Jimmy,1",
            "John,1"
        };

        CollectionAssert.AreEqual(expected, report.ToList());
    }


    [TestMethod]
    public void GetFrequencyReport_HigherFrequencyNameComesFirst()
    {
        var people = new List<Person>
        {
            new() { FirstName = "Alice", LastName = "Rare"   },
            new() { FirstName = "Alice", LastName = "Common" },
            new() { FirstName = "Bob",   LastName = "Common" }
        };

        var report = _sut.GetFrequencyReport(people);

        Assert.AreEqual("Alice,2",  report[0]);
        Assert.AreEqual("Common,2", report[1]);
    }

    [TestMethod]
    public void GetFrequencyReport_SameFrequency_SortedAlphabeticallyAscending()
    {
        var people = new List<Person>
        {
            new() { FirstName = "Zara",  LastName = "Adams" },
            new() { FirstName = "Alice", LastName = "Zane"  }
        };

        var report = _sut.GetFrequencyReport(people);

        Assert.AreEqual("Adams,1", report[0]);
        Assert.AreEqual("Alice,1", report[1]);
        Assert.AreEqual("Zara,1",  report[2]);
        Assert.AreEqual("Zane,1",  report[3]);
    }


    [TestMethod]
    public void GetFrequencyReport_FirstAndLastNamesAreCountedTogether()
    {
        var people = new List<Person>
        {
            new() { FirstName = "Smith", LastName = "Jones" },
            new() { FirstName = "Alice", LastName = "Smith" }
        };

        var report = _sut.GetFrequencyReport(people);
        CollectionAssert.Contains(report.ToList(), "Smith,2");
    }

    [TestMethod]
    public void GetFrequencyReport_NameComparisonIsCaseInsensitive()
    {
        var people = new List<Person>
        {
            new() { FirstName = "alice", LastName = "JONES" },
            new() { FirstName = "Alice", LastName = "Jones" }
        };

        var report = _sut.GetFrequencyReport(people);
        Assert.AreEqual(2, report.Count);  // "alice/Alice" grouped, "JONES/Jones" grouped
    }

    [TestMethod]
    public void GetFrequencyReport_EmptyNames_AreIgnored()
    {
        var people = new List<Person>
        {
            new() { FirstName = "",      LastName = "Smith" },
            new() { FirstName = "Alice", LastName = "     " }
        };

        var report = _sut.GetFrequencyReport(people);
        Assert.AreEqual(2, report.Count);  // only "Smith,1" and "Alice,1"
    }

    [TestMethod]
    public void GetFrequencyReport_EmptyList_ReturnsEmptyReport()
    {
        var report = _sut.GetFrequencyReport(new List<Person>());
        Assert.AreEqual(0, report.Count);
    }

   

    private static IReadOnlyList<Person> BuildExercisePeople() =>
        new List<Person>
        {
            new() { FirstName = "Jimmy",  LastName = "Smith"  },
            new() { FirstName = "Clive",  LastName = "Owen"   },
            new() { FirstName = "James",  LastName = "Brown"  },
            new() { FirstName = "Graham", LastName = "Howe"   },
            new() { FirstName = "John",   LastName = "Howe"   },
            new() { FirstName = "Clive",  LastName = "Smith"  },
            new() { FirstName = "James",  LastName = "Owen"   },
            new() { FirstName = "Graham", LastName = "Brown"  }
        };
}
