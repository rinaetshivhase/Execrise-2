using Microsoft.VisualStudio.TestTools.UnitTesting;
using CsvProcessor.Models;
using CsvProcessor.Services;

namespace CsvProcessor.Tests;

[TestClass]
public class AddressSorterServiceTests
{
    private readonly AddressSorterService _sut = new();


    [TestMethod]
    public void GetSortedAddresses_ExerciseData_MatchesExpectedOutput()
    {
        var people = BuildExercisePeople();
        var result = _sut.GetSortedAddresses(people);

        var expected = new[]
        {
            "65 Ambling Way",
            "8 Crimson Rd",
            "12 Howard St",
            "102 Long Lane",
            "94 Roland St",
            "78 Short Lane",
            "82 Stewart St",
            "49 Sutherland St"
        };

        CollectionAssert.AreEqual(expected, result.ToList());
    }


    [TestMethod]
    public void GetSortedAddresses_SortsByStreetNameNotHouseNumber()
    {
        var people = new List<Person>
        {
            new() { Address = "102 Long Lane"  },
            new() { Address = "65 Ambling Way" }
        };

        var result = _sut.GetSortedAddresses(people);

        Assert.AreEqual("65 Ambling Way", result[0]);
        Assert.AreEqual("102 Long Lane",  result[1]);
    }

    [TestMethod]
    public void GetSortedAddresses_SortIsCaseInsensitive()
    {
        var people = new List<Person>
        {
            new() { Address = "5 zebra Street" },
            new() { Address = "3 Apple Road"   }
        };

        var result = _sut.GetSortedAddresses(people);
        Assert.AreEqual("3 Apple Road",   result[0]);
        Assert.AreEqual("5 zebra Street", result[1]);
    }

    [TestMethod]
    public void GetSortedAddresses_EmptyAddresses_AreExcluded()
    {
        var people = new List<Person>
        {
            new() { Address = ""              },
            new() { Address = "1 Main Street" },
            new() { Address = "   "           }
        };

        var result = _sut.GetSortedAddresses(people);
        Assert.AreEqual(1,              result.Count);
        Assert.AreEqual("1 Main Street", result[0]);
    }

    [TestMethod]
    public void GetSortedAddresses_EmptyList_ReturnsEmptyList()
    {
        var result = _sut.GetSortedAddresses(new List<Person>());
        Assert.AreEqual(0, result.Count);
    }


    [TestMethod]
    public void ExtractStreetName_102LongLane_ReturnsLongLane()
        => Assert.AreEqual("Long Lane",     _sut.ExtractStreetName("102 Long Lane"));

    [TestMethod]
    public void ExtractStreetName_8CrimsonRd_ReturnsCrimsonRd()
        => Assert.AreEqual("Crimson Rd",    _sut.ExtractStreetName("8 Crimson Rd"));

    [TestMethod]
    public void ExtractStreetName_65AmblingWay_ReturnsAmblingWay()
        => Assert.AreEqual("Ambling Way",   _sut.ExtractStreetName("65 Ambling Way"));

    [TestMethod]
    public void ExtractStreetName_49SutherlandSt_ReturnsSutherlandSt()
        => Assert.AreEqual("Sutherland St", _sut.ExtractStreetName("49 Sutherland St"));

    [TestMethod]
    public void ExtractStreetName_NoLeadingNumber_ReturnsFullAddress()
        => Assert.AreEqual("The High Street", _sut.ExtractStreetName("The High Street"));

    [TestMethod]
    public void ExtractStreetName_EmptyString_ReturnsEmpty()
        => Assert.AreEqual("", _sut.ExtractStreetName(""));

    

    private static IReadOnlyList<Person> BuildExercisePeople() =>
        new List<Person>
        {
            new() { Address = "102 Long Lane"    },
            new() { Address = "65 Ambling Way"   },
            new() { Address = "82 Stewart St"    },
            new() { Address = "12 Howard St"     },
            new() { Address = "78 Short Lane"    },
            new() { Address = "49 Sutherland St" },
            new() { Address = "8 Crimson Rd"     },
            new() { Address = "94 Roland St"     }
        };
}
