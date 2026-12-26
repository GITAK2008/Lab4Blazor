using System.ComponentModel.DataAnnotations;

namespace Lab4Blazor.DataAccess.Model;

public class CreateTripSheetInput
{
    [Range(1, long.MaxValue, ErrorMessage = "Выберите автомобиль")]
    public long VehicleId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Выберите водителя")]
    public long DriverId { get; set; }

    [Required(ErrorMessage = "Укажите дату выезда")]
    public DateOnly ServiceDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public DateTime DepartureAt { get; set; } = DateTime.Now;

    [Range(0, 99999999, ErrorMessage = "Одометр не может быть отрицательным")]
    public decimal OdometerStartKm { get; set; }

    public long? ClientId { get; set; }

    [StringLength(40, ErrorMessage = "Номер путевого листа не длиннее 40 символов")]
    public string? SheetNumber { get; set; }

    public string? RouteDescription { get; set; }

    public string? Notes { get; set; }
}

public class CloseTripSheetInput
{
    public long TripSheetId { get; set; }

    [Range(0, 99999999, ErrorMessage = "Одометр не может быть отрицательным")]
    public decimal OdometerEndKm { get; set; }

    [Range(0, 99999999, ErrorMessage = "Расход горючего не может быть отрицательным")]
    public decimal? FuelConsumedL { get; set; }

    public DateTime? ReturnAt { get; set; }
}

public class CreateDriverInput
{
    [Required(ErrorMessage = "Укажите фамилию")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Укажите имя")]
    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Укажите номер водительского удостоверения")]
    public string? LicenseNumber { get; set; }

    [Required(ErrorMessage = "Укажите категорию прав")]
    public string? LicenseCategory { get; set; } = "B";

    public DateOnly? LicenseValidUntil { get; set; }

    public DateOnly? HiredOn { get; set; }
}

public class CreateVehicleInput
{
    [Required(ErrorMessage = "Укажите государственный номер")]
    public string? RegistrationNumber { get; set; }

    [Required(ErrorMessage = "Укажите марку")]
    public string? Make { get; set; }

    [Required(ErrorMessage = "Укажите модель")]
    public string? Model { get; set; }

    [Required(ErrorMessage = "Укажите тип топлива")]
    public string? FuelType { get; set; }

    [Range(1900, 2100, ErrorMessage = "Некорректный год выпуска")]
    public short? ManufactureYear { get; set; }

    public string? Vin { get; set; }

    public string? VehicleType { get; set; }

    [Range(0, 1000, ErrorMessage = "Некорректная норма расхода")]
    public decimal? FuelRateLPer100km { get; set; }

    [Range(0, 100000, ErrorMessage = "Некорректный объём бака")]
    public decimal? TankCapacityL { get; set; }
}

public class CreateClientInput
{
    [Required(ErrorMessage = "Укажите наименование клиента")]
    public string? FullName { get; set; }

    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    public string? Email { get; set; }

    public string? Address { get; set; }
}
