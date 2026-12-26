using GraphQL;
using GraphQL.Client.Http;
using Lab4Blazor.DataAccess.Model;

namespace Lab4Blazor.DataAccess
{
    /// <summary>
    /// Запросы (Query) к GraphQL API «Транспортные услуги» (HotChocolate, /graphgl).
    /// </summary>
    public class Query : GraphQlServiceBase
    {
        private const string DriverFields =
            "id lastName firstName middleName dateOfBirth phone email licenseNumber licenseCategory licenseValidUntil hiredOn isActive fullName";

        private const string TripSheetFields =
            "id sheetNumber serviceDate vehicleId vehicleRegistrationNumber vehicleMake vehicleModel " +
            "driverId driverFullName clientId clientName departureAt returnAt odometerStartKm odometerEndKm " +
            "mileageKm fuelConsumedL routeDescription notes";

        private const string VehicleUsageFields =
            "id registrationNumber make model manufactureYear vehicleType fuelType fuelRateLPer100km " +
            "tankCapacityL isActive tripsCount usageDates";

        public Query(GraphQLHttpClient client) : base(client)
        {
        }

        // п. 2 — карточка водителя
        public async Task<DriverCard?> GetDriverCardAsync(long id, DateOnly? from = null, DateOnly? to = null,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query DriverCard($id: Long!, $from: LocalDate, $to: LocalDate) {
                      driverCard(id: $id, from: $from, to: $to) {
                        from to tripsCount workedDays workedHours totalMileageKm totalFuelConsumedL
                        firstTripDate lastTripDate
                        driver { {{DriverFields}} }
                      }
                    }
                    """,
                Variables = new { id, from, to }
            };

            var data = await SendQueryAsync<DriverCardResponse>(request, cancellationToken);
            return data.DriverCard;
        }

        // п. 3 — справка по автомобилю
        public async Task<VehicleReport?> GetVehicleReportAsync(long id, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query VehicleReport($id: Long!) {
                      vehicleReport(id: $id) {
                        id registrationNumber make model manufactureYear vin vehicleType fuelType
                        fuelRateLPer100km tankCapacityL isActive tripsCount totalMileageKm totalFuelConsumedL
                        avgConsumptionLPer100Km firstUsedOn lastUsedOn usageDates
                      }
                    }
                    """,
                Variables = new { id }
            };

            var data = await SendQueryAsync<VehicleReportResponse>(request, cancellationToken);
            return data.VehicleReport;
        }

        // п. 4 — расход горючего по каждому автомобилю за период
        public async Task<List<VehicleFuelReport>> GetFuelConsumptionByPeriodAsync(DateOnly from, DateOnly to,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    query FuelConsumption($from: LocalDate!, $to: LocalDate!) {
                      fuelConsumptionByPeriod(from: $from, to: $to) {
                        vehicleId registrationNumber make model fuelType fuelRateLPer100km
                        tripsCount totalMileageKm totalFuelConsumedL avgConsumptionLPer100Km
                      }
                    }
                    """,
                Variables = new { from, to }
            };

            var data = await SendQueryAsync<FuelConsumptionResponse>(request, cancellationToken);
            return data.FuelConsumptionByPeriod;
        }

        // п. 4 — пробег заданного автомобиля за период
        public async Task<VehicleMileageReport?> GetVehicleMileageAsync(long vehicleId, DateOnly from, DateOnly to,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    query VehicleMileage($vehicleId: Long!, $from: LocalDate!, $to: LocalDate!) {
                      vehicleMileage(vehicleId: $vehicleId, from: $from, to: $to) {
                        vehicleId registrationNumber make model from to tripsCount totalMileageKm totalFuelConsumedL
                      }
                    }
                    """,
                Variables = new { vehicleId, from, to }
            };

            var data = await SendQueryAsync<VehicleMileageResponse>(request, cancellationToken);
            return data.VehicleMileage;
        }

        // п. 5 — общий список водителей с персональными данными
        public async Task<List<DriverPersonalInfo>> GetAllDriversWithPersonalDataAsync(
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query {
                      allDriversWithPersonalData { {{DriverFields}} }
                    }
                    """
            };

            var data = await SendQueryAsync<DriversResponse>(request, cancellationToken);
            return data.AllDriversWithPersonalData;
        }

        // п. 5 — общий список автомобилей с датами задействования
        public async Task<List<VehicleUsageInfo>> GetAllVehiclesWithUsageDatesAsync(
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query {
                      allVehiclesWithUsageDates { {{VehicleUsageFields}} }
                    }
                    """
            };

            var data = await SendQueryAsync<VehiclesResponse>(request, cancellationToken);
            return data.AllVehiclesWithUsageDates;
        }

        // п. 6 — табель рабочего времени по водителям
        public async Task<List<DriverTimesheet>> GetDriverTimesheetsAsync(DateOnly from, DateOnly to,
            long? driverId = null, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    query DriverTimesheets($from: LocalDate!, $to: LocalDate!, $driverId: Long) {
                      driverTimesheets(from: $from, to: $to, driverId: $driverId) {
                        driverId fullName from to daysWorked hoursWorked tripsCount totalMileageKm
                        days { date hours tripsCount mileageKm }
                      }
                    }
                    """,
                Variables = new { from, to, driverId }
            };

            var data = await SendQueryAsync<DriverTimesheetsResponse>(request, cancellationToken);
            return data.DriverTimesheets;
        }

        // п. 6 — список путевых листов на заданную дату
        public async Task<List<TripSheetInfo>> GetTripSheetsByDateAsync(DateOnly date,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query TripSheetsByDate($date: LocalDate!) {
                      tripSheetsByDate(date: $date) { {{TripSheetFields}} }
                    }
                    """,
                Variables = new { date }
            };

            var data = await SendQueryAsync<TripSheetsByDateResponse>(request, cancellationToken);
            return data.TripSheetsByDate;
        }

        // п. 6 — общий расход горючего и общий пробег за период
        public async Task<FleetSummary> GetFleetSummaryAsync(DateOnly from, DateOnly to,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    query FleetSummary($from: LocalDate!, $to: LocalDate!) {
                      fleetSummary(from: $from, to: $to) {
                        from to tripsCount vehiclesUsed driversUsed
                        totalMileageKm totalFuelConsumedL avgConsumptionLPer100Km
                      }
                    }
                    """,
                Variables = new { from, to }
            };

            var data = await SendQueryAsync<FleetSummaryResponse>(request, cancellationToken);
            return data.FleetSummary;
        }

        // дополнительные выборки

        public async Task<List<TripSheetInfo>> GetAllTripSheetsAsync(CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query {
                      allTripSheets { {{TripSheetFields}} }
                    }
                    """
            };

            var data = await SendQueryAsync<AllTripSheetsResponse>(request, cancellationToken);
            return data.AllTripSheets;
        }

        public async Task<List<TripSheetInfo>> GetTripSheetsByVehiclePeriodAsync(long vehicleId, DateOnly from,
            DateOnly to, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    query TripSheetsByVehiclePeriod($vehicleId: Long!, $from: LocalDate!, $to: LocalDate!) {
                      tripSheetsByVehiclePeriod(vehicleId: $vehicleId, from: $from, to: $to) { {{TripSheetFields}} }
                    }
                    """,
                Variables = new { vehicleId, from, to }
            };

            var data = await SendQueryAsync<TripSheetsByVehiclePeriodResponse>(request, cancellationToken);
            return data.TripSheetsByVehiclePeriod;
        }

        public async Task<List<Client>> GetAllClientsAsync(CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    query {
                      allClients { id fullName phone email address createdAt }
                    }
                    """
            };

            var data = await SendQueryAsync<ClientsResponse>(request, cancellationToken);
            return data.AllClients;
        }
    }
}
