namespace Lab4Blazor.DataAccess.Model;

// Типизированные обёртки ответов: имя свойства совпадает с именем поля в GraphQL-схеме API.

public class DriverCardResponse
{
    public DriverCard? DriverCard { get; set; }
}

public class VehicleReportResponse
{
    public VehicleReport? VehicleReport { get; set; }
}

public class FuelConsumptionResponse
{
    public List<VehicleFuelReport> FuelConsumptionByPeriod { get; set; } = new();
}

public class VehicleMileageResponse
{
    public VehicleMileageReport? VehicleMileage { get; set; }
}

public class DriversResponse
{
    public List<DriverPersonalInfo> AllDriversWithPersonalData { get; set; } = new();
}

public class VehiclesResponse
{
    public List<VehicleUsageInfo> AllVehiclesWithUsageDates { get; set; } = new();
}

public class DriverTimesheetsResponse
{
    public List<DriverTimesheet> DriverTimesheets { get; set; } = new();
}

public class TripSheetsByDateResponse
{
    public List<TripSheetInfo> TripSheetsByDate { get; set; } = new();
}

public class TripSheetsByVehiclePeriodResponse
{
    public List<TripSheetInfo> TripSheetsByVehiclePeriod { get; set; } = new();
}

public class AllTripSheetsResponse
{
    public List<TripSheetInfo> AllTripSheets { get; set; } = new();
}

public class FleetSummaryResponse
{
    public FleetSummary FleetSummary { get; set; } = null!;
}

public class ClientsResponse
{
    public List<Client> AllClients { get; set; } = new();
}

public class CreateTripSheetResponse
{
    public TripSheetInfo CreateTripSheet { get; set; } = null!;
}

public class CloseTripSheetResponse
{
    public TripSheetInfo? CloseTripSheet { get; set; }
}

public class CreateDriverResponse
{
    public DriverPersonalInfo CreateDriver { get; set; } = null!;
}

public class CreateVehicleResponse
{
    public VehicleUsageInfo CreateVehicle { get; set; } = null!;
}

public class CreateClientResponse
{
    public Client CreateClient { get; set; } = null!;
}

public class DeleteDriverResponse
{
    public bool DeleteDriver { get; set; }
}

public class DeleteVehicleResponse
{
    public bool DeleteVehicle { get; set; }
}

public class DeleteClientResponse
{
    public bool DeleteClient { get; set; }
}

public class DeleteTripSheetResponse
{
    public bool DeleteTripSheet { get; set; }
}
