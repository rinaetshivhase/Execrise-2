using CsvProcessor.Services;



if (args.Length < 1)
{
    Console.Error.WriteLine("Usage: CsvProcessor <input.csv> [output-dir]");
    return 1;
}

var inputPath   = args[0];
var outputDir   = args.Length > 1 ? args[1] : Directory.GetCurrentDirectory();
var namesFile   = Path.Combine(outputDir, "name_frequencies.txt");
var addressFile = Path.Combine(outputDir, "sorted_addresses.txt");

try
{
    var parser         = new CsvParserService();
    var nameService    = new NameFrequencyService();
    var addressService = new AddressSorterService();
    var writer         = new ReportWriterService();

    Console.WriteLine($"Reading : {inputPath}");
    var people = parser.Parse(inputPath);
    Console.WriteLine($"  {people.Count} record(s) loaded.");

    writer.Write(namesFile,   nameService.GetFrequencyReport(people));
    writer.Write(addressFile, addressService.GetSortedAddresses(people));

    Console.WriteLine($"Written : {namesFile}");
    Console.WriteLine($"Written : {addressFile}");
    return 0;
}
catch (FileNotFoundException ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 2;
}
catch (InvalidDataException ex)
{
    Console.Error.WriteLine($"Data error: {ex.Message}");
    return 3;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unexpected error: {ex}");
    return 99;
}
