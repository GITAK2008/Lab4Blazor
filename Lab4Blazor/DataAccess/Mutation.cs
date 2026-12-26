using GraphQL;
using GraphQL.Client.Http;
using Lab4Blazor.DataAccess.Model;

namespace Lab4Blazor.DataAccess
{
    /// <summary>
    /// Мутации (Mutation) GraphQL API «Транспортные услуги» (HotChocolate, /graphgl).
    /// </summary>
    public class Mutation : GraphQlServiceBase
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

        public Mutation(GraphQLHttpClient client) : base(client)
        {
        }

        // п. 1 — сформировать путевой лист на заданный автомобиль и водителя
        public async Task<TripSheetInfo> CreateTripSheetAsync(CreateTripSheetInput input,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    mutation CreateTripSheet($input: CreateTripSheetInput!) {
                      createTripSheet(input: $input) { {{TripSheetFields}} }
                    }
                    """,
                Variables = new
                {
                    input = new
                    {
                        vehicleId = input.VehicleId,
                        driverId = input.DriverId,
                        serviceDate = input.ServiceDate,
                        departureAt = AsUtc(input.DepartureAt),
                        odometerStartKm = input.OdometerStartKm,
                        clientId = input.ClientId,
                        sheetNumber = NullIfWhiteSpace(input.SheetNumber),
                        routeDescription = NullIfWhiteSpace(input.RouteDescription),
                        notes = NullIfWhiteSpace(input.Notes)
                    }
                }
            };

            var data = await SendMutationAsync<CreateTripSheetResponse>(request, cancellationToken);
            return data.CreateTripSheet;
        }

        // закрытие путевого листа
        public async Task<TripSheetInfo?> CloseTripSheetAsync(CloseTripSheetInput input,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    mutation CloseTripSheet($input: CloseTripSheetInput!) {
                      closeTripSheet(input: $input) { {{TripSheetFields}} }
                    }
                    """,
                Variables = new
                {
                    input = new
                    {
                        tripSheetId = input.TripSheetId,
                        odometerEndKm = input.OdometerEndKm,
                        fuelConsumedL = input.FuelConsumedL,
                        returnAt = input.ReturnAt.HasValue ? AsUtc(input.ReturnAt.Value) : (DateTime?)null
                    }
                }
            };

            var data = await SendMutationAsync<CloseTripSheetResponse>(request, cancellationToken);
            return data.CloseTripSheet;
        }

        public async Task<DriverPersonalInfo> CreateDriverAsync(CreateDriverInput input,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    mutation CreateDriver($input: CreateDriverInput!) {
                      createDriver(input: $input) { {{DriverFields}} }
                    }
                    """,
                Variables = new
                {
                    input = new
                    {
                        lastName = input.LastName!.Trim(),
                        firstName = input.FirstName!.Trim(),
                        middleName = NullIfWhiteSpace(input.MiddleName),
                        dateOfBirth = input.DateOfBirth,
                        phone = NullIfWhiteSpace(input.Phone),
                        email = NullIfWhiteSpace(input.Email),
                        licenseNumber = input.LicenseNumber!.Trim(),
                        licenseCategory = input.LicenseCategory!.Trim(),
                        licenseValidUntil = input.LicenseValidUntil,
                        hiredOn = input.HiredOn
                    }
                }
            };

            var data = await SendMutationAsync<CreateDriverResponse>(request, cancellationToken);
            return data.CreateDriver;
        }

        public async Task<VehicleUsageInfo> CreateVehicleAsync(CreateVehicleInput input,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = $$"""
                    mutation CreateVehicle($input: CreateVehicleInput!) {
                      createVehicle(input: $input) { {{VehicleUsageFields}} }
                    }
                    """,
                Variables = new
                {
                    input = new
                    {
                        registrationNumber = input.RegistrationNumber!.Trim(),
                        make = input.Make!.Trim(),
                        model = input.Model!.Trim(),
                        fuelType = input.FuelType!.Trim(),
                        manufactureYear = input.ManufactureYear,
                        vin = NullIfWhiteSpace(input.Vin),
                        vehicleType = NullIfWhiteSpace(input.VehicleType),
                        fuelRateLPer100km = input.FuelRateLPer100km,
                        tankCapacityL = input.TankCapacityL
                    }
                }
            };

            var data = await SendMutationAsync<CreateVehicleResponse>(request, cancellationToken);
            return data.CreateVehicle;
        }

        public async Task<Client> CreateClientAsync(CreateClientInput input,
            CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = """
                    mutation CreateClient($input: CreateClientInput!) {
                      createClient(input: $input) { id fullName phone email address createdAt }
                    }
                    """,
                Variables = new
                {
                    input = new
                    {
                        fullName = input.FullName!.Trim(),
                        phone = NullIfWhiteSpace(input.Phone),
                        email = NullIfWhiteSpace(input.Email),
                        address = NullIfWhiteSpace(input.Address)
                    }
                }
            };

            var data = await SendMutationAsync<CreateClientResponse>(request, cancellationToken);
            return data.CreateClient;
        }

        public async Task<bool> DeleteDriverAsync(long id, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = "mutation DeleteDriver($id: Long!) { deleteDriver(id: $id) }",
                Variables = new { id }
            };

            var data = await SendMutationAsync<DeleteDriverResponse>(request, cancellationToken);
            return data.DeleteDriver;
        }

        public async Task<bool> DeleteVehicleAsync(long id, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = "mutation DeleteVehicle($id: Long!) { deleteVehicle(id: $id) }",
                Variables = new { id }
            };

            var data = await SendMutationAsync<DeleteVehicleResponse>(request, cancellationToken);
            return data.DeleteVehicle;
        }

        public async Task<bool> DeleteClientAsync(long id, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = "mutation DeleteClient($id: Long!) { deleteClient(id: $id) }",
                Variables = new { id }
            };

            var data = await SendMutationAsync<DeleteClientResponse>(request, cancellationToken);
            return data.DeleteClient;
        }

        public async Task<bool> DeleteTripSheetAsync(long id, CancellationToken cancellationToken = default)
        {
            var request = new GraphQLRequest
            {
                Query = "mutation DeleteTripSheet($id: Long!) { deleteTripSheet(id: $id) }",
                Variables = new { id }
            };

            var data = await SendMutationAsync<DeleteTripSheetResponse>(request, cancellationToken);
            return data.DeleteTripSheet;
        }

        private static DateTime AsUtc(DateTime value) =>
            value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private static string? NullIfWhiteSpace(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
