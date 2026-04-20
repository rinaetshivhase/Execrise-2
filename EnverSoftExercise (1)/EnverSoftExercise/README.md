# EnverSoft Developer Exercise #2 – CSV Processor

A .NET 8 console application that reads a CSV file and produces two sorted
text files.

## Solution structure

```
EnverSoftExercise/
├── CsvProcessor/               # Console application
│   ├── Models/
│   │   └── Person.cs           # Data model
│   ├── Services/
│   │   ├── CsvParserService.cs      # Reads + parses the CSV
│   │   ├── NameFrequencyService.cs  # Builds the name-frequency report
│   │   ├── AddressSorterService.cs  # Sorts addresses by street name
│   │   └── ReportWriterService.cs   # Writes output text files
│   └── Program.cs              # Entry point / wiring
│
└── CsvProcessor.Tests/         # MsTest test project
    ├── TestData/
    │   ├── standard.csv        # Exact data from the exercise spec
    │   └── quoted_fields.csv   # Edge-case fixture (quoted commas)
    ├── CsvParserServiceTests.cs
    ├── NameFrequencyServiceTests.cs
    ├── AddressSorterServiceTests.cs
    └── IntegrationTests.cs     # Full end-to-end pipeline test
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Build

```bash
dotnet build
```

## Run

```bash
dotnet run --project CsvProcessor -- <path/to/Data.csv> [output-directory]
```

**Example** (outputs to current directory):

```bash
dotnet run --project CsvProcessor -- Data.csv
```

This produces two files:

| File | Contents |
|------|----------|
| `name_frequencies.txt` | Combined first/last name counts, frequency ↓ then A–Z |
| `sorted_addresses.txt` | Addresses sorted alphabetically by street name |

### Expected output for the supplied `Data.csv`

**name_frequencies.txt**
```
Brown,2
Clive,2
Graham,2
Howe,2
James,2
Owen,2
Smith,2
Jimmy,1
John,1
```

**sorted_addresses.txt**
```
65 Ambling Way
8 Crimson Rd
12 Howard St
102 Long Lane
94 Roland St
78 Short Lane
82 Stewart St
49 Sutherland St
```

## Test

```bash
dotnet test
```

The test suite covers:

- **`CsvParserServiceTests`** – file not found, missing columns, quoted
  commas, non-standard column order, case-insensitive headers, blank line
  skipping, `SplitLine` edge cases.
- **`NameFrequencyServiceTests`** – exact spec output, ordering (frequency
  then alpha), first/last name combined counting, case-insensitive grouping,
  blank name filtering.
- **`AddressSorterServiceTests`** – exact spec output, street-name extraction
  (Theory), numeric-prefix stripping, case-insensitive sort, empty address
  filtering.
- **`IntegrationTests`** – full pipeline wired end-to-end against the
  standard fixture, both output files asserted line-by-line.
