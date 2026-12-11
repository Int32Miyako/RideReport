using CsvHelper;
using RideReport.RideAnalyzer.Models;

namespace RideReport.RideAnalyzer;

public class Analyzer
{
    public List<RideResult> AnalyzeCsv(string csvFilePath)
    {
        using var csv = CsvReader.FromFile(csvFilePath, CsvReaderOptions.For<RideResult>());
        var results = csv.GetRecords<RideResult>().ToList();
        return results;
    }
}
