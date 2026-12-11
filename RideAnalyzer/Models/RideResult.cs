using CsvHelper;

namespace RideReport.RideAnalyzer.Models;

[CsvRecord]
[CsvOptions(Separator = ';', HasHeader = true, Culture = "ru-RU")]
public partial class RideResult
{
    public int Id { get; set; }

    [CsvFormat("yyyy-MM-dd")]
    public DateOnly Date { get; set; }

    public string ExerciseName { get; set; } = "";
    public string DayNight { get; set; } = "";
    public int CadetId { get; set; }
    public string Name { get; set; } = "";
    public string Rank { get; set; } = "";
    public string Position { get; set; } = "";
    public string Company { get; set; } = "";
    public string Platoon { get; set; } = "";
    public string MilId { get; set; } = "";
    public DateOnly? BirthDate { get; set; }
    public string DraftMonth { get; set; } = "";
    public string Education { get; set; } = "";
    public string LicenseSeries { get; set; } = "";
    public string LicenseIssuer { get; set; } = "";
    public DateOnly? LicenseIssueDate { get; set; }
    public int ExerciseId { get; set; }
    public decimal? DistanceKm { get; set; }
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = "";
    public string VehicleNumber { get; set; } = "";
    public int? PlannedLaps { get; set; }
    public decimal? OdoStart { get; set; }
    public decimal? OdoEnd { get; set; }
    public string ExerciseTime { get; set; } = "";
    public int? SpeedGrade { get; set; }
    public string TimeForGrade { get; set; } = "";
    public decimal? AvgSpeed { get; set; }
    public int? Error1 { get; set; }
    public int? Error2 { get; set; }
    public int? Error3 { get; set; }
    public int? Error4 { get; set; }
    public int? Error5 { get; set; }

    public int MarkTotal { get; set; }
    public decimal? AverageGrade { get; set; }

    [CsvBooleanValues("да", "нет")]
    public bool? Passed { get; set; }

    [CsvBooleanValues("да", "нет")]
    public bool? IsFinished { get; set; }

    public string Note { get; set; } = "";
}
