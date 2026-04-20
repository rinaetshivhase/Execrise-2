using Microsoft.VisualStudio.TestTools.UnitTesting;
using CsvProcessor.Services;

namespace CsvProcessor.Tests;

[TestClass]
public class CsvParserServiceTests
{
    private readonly CsvParserService _sut = new();

    

    [TestMethod]
    public void Parse_StandardFile_ReturnsCorrectRecordCount()
    {
        var people = _sut.Parse(TestPath("standard.csv"));
        Assert.AreEqual(8, people.Count);
    }

    [TestMethod]
    public void Parse_StandardFile_FirstRecordMappedCorrectly()
    {
        var people = _sut.Parse(TestPath("standard.csv"));
        var first  = people[0];

        Assert.AreEqual("Jimmy",         first.FirstName);
        Assert.AreEqual("Smith",         first.LastName);
        Assert.AreEqual("102 Long Lane", first.Address);
        Assert.AreEqual("29384857",      first.PhoneNumber);
    }

    [TestMethod]
    public void Parse_QuotedAddressContainingComma_ParsedAsSingleField()
    {
        var people = _sut.Parse(TestPath("quoted_fields.csv"));
        Assert.AreEqual("12 Oak, Lane", people[0].Address);
    }

    [TestMethod]
    [ExpectedException(typeof(FileNotFoundException))]
    public void Parse_FileDoesNotExist_ThrowsFileNotFoundException()
    {
        _sut.Parse("nonexistent_file.csv");
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidDataException))]
    public void Parse_HeaderOnlyFile_ThrowsInvalidDataException()
    {
        var path = WriteTempCsv("FirstName,LastName,Address,PhoneNumber");
        _sut.Parse(path);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidDataException))]
    public void Parse_MissingRequiredColumn_ThrowsInvalidDataException()
    {
        var path = WriteTempCsv(
            "FirstName,LastName,Address",
            "Alice,Smith,1 Main St");
        _sut.Parse(path);
    }

    [TestMethod]
    public void Parse_ColumnsInNonStandardOrder_StillMapsFieldsCorrectly()
    {
        var path = WriteTempCsv(
            "PhoneNumber,Address,LastName,FirstName",
            "99999999,7 Hill Rd,Jones,Bob");

        var people = _sut.Parse(path);

        Assert.AreEqual(1,           people.Count);
        Assert.AreEqual("Bob",       people[0].FirstName);
        Assert.AreEqual("Jones",     people[0].LastName);
        Assert.AreEqual("7 Hill Rd", people[0].Address);
        Assert.AreEqual("99999999",  people[0].PhoneNumber);
    }

    [TestMethod]
    public void Parse_HeaderColumnNamesAreCaseInsensitive()
    {
        var path = WriteTempCsv(
            "FIRSTNAME,LASTNAME,ADDRESS,PHONENUMBER",
            "Eve,Brown,3 Pine Ave,12345678");

        var people = _sut.Parse(path);
        Assert.AreEqual("Eve", people[0].FirstName);
    }

    [TestMethod]
    public void Parse_BlankLinesInFile_AreIgnored()
    {
        var path = WriteTempCsv(
            "FirstName,LastName,Address,PhoneNumber",
            "",
            "Alice,Smith,1 Oak St,11111111",
            "  ",
            "Bob,Jones,2 Elm St,22222222");

        var people = _sut.Parse(path);
        Assert.AreEqual(2, people.Count);
    }

    

    [TestMethod]
    public void SplitLine_SimpleLine_SplitsOnCommas()
    {
        var fields = _sut.SplitLine("a,b,c");
        CollectionAssert.AreEqual(new[] { "a", "b", "c" }, fields);
    }

    [TestMethod]
    public void SplitLine_QuotedFieldWithComma_TreatedAsSingleField()
    {
        var fields = _sut.SplitLine("Alice,\"12 Oak, Lane\",99");
        Assert.AreEqual(3,              fields.Length);
        Assert.AreEqual("12 Oak, Lane", fields[1]);
    }

    [TestMethod]
    public void SplitLine_LeadingAndTrailingWhitespace_IsTrimmed()
    {
        var fields = _sut.SplitLine("  Alice , Smith , 1 Main ");
        CollectionAssert.AreEqual(new[] { "Alice", "Smith", "1 Main" }, fields);
    }

    

    private static string TestPath(string filename) =>
        Path.Combine(AppContext.BaseDirectory, "TestData", filename);

    private static string WriteTempCsv(params string[] lines)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.csv");
        File.WriteAllLines(path, lines);
        return path;
    }
}
