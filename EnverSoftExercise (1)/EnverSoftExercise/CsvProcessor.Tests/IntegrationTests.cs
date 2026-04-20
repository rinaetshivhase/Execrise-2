using Microsoft.VisualStudio.TestTools.UnitTesting;
using CsvProcessor.Services;

namespace CsvProcessor.Tests;

[TestClass]
public class IntegrationTests
{
    [TestMethod]
    public void FullPipeline_ExerciseCsv_ProducesCorrectNameFrequencyFile()
    {
        var (namesFile, _) = RunPipeline();
        var lines = File.ReadAllLines(namesFile);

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

        CollectionAssert.AreEqual(expected, lines);
    }

    [TestMethod]
    public void FullPipeline_ExerciseCsv_ProducesCorrectSortedAddressFile()
    {
        var (_, addressFile) = RunPipeline();
        var lines = File.ReadAllLines(addressFile);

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

        CollectionAssert.AreEqual(expected, lines);
    }


    private static (string namesFile, string addressFile) RunPipeline()
    {
        var inputPath   = Path.Combine(AppContext.BaseDirectory, "TestData", "standard.csv");
        var outputDir   = Path.Combine(Path.GetTempPath(), $"enversoft_{Guid.NewGuid()}");

        Directory.CreateDirectory(outputDir);

        var parser         = new CsvParserService();
        var nameService    = new NameFrequencyService();
        var addressService = new AddressSorterService();
        var writer         = new ReportWriterService();

        var people      = parser.Parse(inputPath);
        var namesFile   = Path.Combine(outputDir, "name_frequencies.txt");
        var addressFile = Path.Combine(outputDir, "sorted_addresses.txt");

        writer.Write(namesFile,   nameService.GetFrequencyReport(people));
        writer.Write(addressFile, addressService.GetSortedAddresses(people));

        return (namesFile, addressFile);
    }
}
