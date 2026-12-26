namespace Lab4Blazor.DataAccess.Model;

public class Client
{
    public long Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DriverPersonalInfo
{
    public long Id { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string LicenseNumber { get; set; } = null!;
    public string LicenseCategory { get; set; } = null!;
    public DateOnly? LicenseValidUntil { get; set; }
    public DateOnly? HiredOn { get; set; }
    public bool IsActive { get; set; }
    public string FullName { get; set; } = null!;
}

public class DriverCard
{
    public DriverPersonalInfo Driver { get; set; } = null!;
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int TripsCount { get; set; }
    public int WorkedDays { get; set; }
    public decimal WorkedHours { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public DateOnly? FirstTripDate { get; set; }
    public DateOnly? LastTripDate { get; set; }
}

public class DriverTimesheet
{
    public long DriverId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public int DaysWorked { get; set; }
    public decimal HoursWorked { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public List<DriverWorkDay> Days { get; set; } = new();
}

public class DriverWorkDay
{
    public DateOnly Date { get; set; }
    public decimal Hours { get; set; }
    public int TripsCount { get; set; }
    public decimal MileageKm { get; set; }
}

public class VehicleUsageInfo
{
    public long Id { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public short? ManufactureYear { get; set; }
    public string? VehicleType { get; set; }
    public string FuelType { get; set; } = null!;
    public decimal? FuelRateLPer100km { get; set; }
    public decimal? TankCapacityL { get; set; }
    public bool IsActive { get; set; }
    public int TripsCount { get; set; }
    public List<DateOnly> UsageDates { get; set; } = new();
}

public class VehicleReport
{
    public long Id { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public short? ManufactureYear { get; set; }
    public string? Vin { get; set; }
    public string? VehicleType { get; set; }
    public string FuelType { get; set; } = null!;
    public decimal? FuelRateLPer100km { get; set; }
    public decimal? TankCapacityL { get; set; }
    public bool IsActive { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public decimal? AvgConsumptionLPer100Km { get; set; }
    public DateOnly? FirstUsedOn { get; set; }
    public DateOnly? LastUsedOn { get; set; }
    public List<DateOnly> UsageDates { get; set; } = new();
}

public class VehicleFuelReport
{
    public long VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string FuelType { get; set; } = null!;
    public decimal? FuelRateLPer100km { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public decimal? AvgConsumptionLPer100Km { get; set; }
}

public class VehicleMileageReport
{
    public long VehicleId { get; set; }
    public string RegistrationNumber { get; set; } = null!;
    public string Make { get; set; } = null!;
    public string Model { get; set; } = null!;
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public int TripsCount { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
}

public class FleetSummary
{
    public DateOnly From { get; set; }
    public DateOnly To { get; set; }
    public int TripsCount { get; set; }
    public int VehiclesUsed { get; set; }
    public int DriversUsed { get; set; }
    public decimal TotalMileageKm { get; set; }
    public decimal TotalFuelConsumedL { get; set; }
    public decimal? AvgConsumptionLPer100Km { get; set; }
}

public class TripSheetInfo
{
    public long Id { get; set; }
    public string SheetNumber { get; set; } = null!;
    public DateOnly ServiceDate { get; set; }
    public long VehicleId { get; set; }
    public string VehicleRegistrationNumber { get; set; } = null!;
    public string VehicleMake { get; set; } = null!;
    public string VehicleModel { get; set; } = null!;
    public long DriverId { get; set; }
    public string DriverFullName { get; set; } = null!;
    public long? ClientId { get; set; }
    public string? ClientName { get; set; }
    public DateTime DepartureAt { get; set; }
    public DateTime? ReturnAt { get; set; }
    public decimal OdometerStartKm { get; set; }
    public decimal? OdometerEndKm { get; set; }
    public decimal? MileageKm { get; set; }
    public decimal? FuelConsumedL { get; set; }
    public string? RouteDescription { get; set; }
    public string? Notes { get; set; }
}
