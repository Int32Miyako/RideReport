using RideReport.RideAnalyzer;

namespace RideReport;

public static class Program
{
    public static int Main(string[] args)
    {
        var csvFilePath = args.Length == 0 ? FindDefaultCsvPath() : Path.GetFullPath(args[0]);
        if (!File.Exists(csvFilePath))
        {
            Console.Error.WriteLine($"CSV-файл не найден: {csvFilePath}");
            Console.Error.WriteLine("Укажите путь: dotnet run -- \"путь к файлу.csv\"");
            return 1;
        }

        var analyzer = new Analyzer();
        var results = analyzer.AnalyzeCsv(csvFilePath);
        Console.WriteLine($"Загружено заездов: {results.Count}");
        return 0;
    }

    private static string FindDefaultCsvPath()
    {
        var relativePath = Path.Combine("Storage", "ride_report.csv");
        var workingDirectoryPath = Path.GetFullPath(relativePath);
        if (File.Exists(workingDirectoryPath))
            return workingDirectoryPath;

        for (var directory = new DirectoryInfo(AppContext.BaseDirectory);
             directory is not null;
             directory = directory.Parent)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
                return candidate;
        }

        return workingDirectoryPath;
    }
}
