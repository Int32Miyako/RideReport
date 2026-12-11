using RideReport.RideAnalyzer;

namespace RideReport;

public static class Program
{
    public static void Main(string[] args)
    {
        var analyzer = new Analyzer();
        
        analyzer.AnalyzeCsv("Storage/data.csv");
    }
}