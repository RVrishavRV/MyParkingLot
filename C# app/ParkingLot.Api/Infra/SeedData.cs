using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLot.Api.Infra
{
    public static class SeedData
    {
        public static void SeedInitialTickets(IAttendantService attendantService)
        {
            // Two-wheelers
            attendantService.ParkVehicle("KA-01-AB-1001", VehicleType.TwoWheeler);
            attendantService.ParkVehicle("BR-27-EW-1002", VehicleType.TwoWheeler);
            attendantService.ParkVehicle("AP-02-AY-1003", VehicleType.TwoWheeler);

            // Four-wheelers
            attendantService.ParkVehicle("KA-01-BV-2001", VehicleType.FourWheeler);
            attendantService.ParkVehicle("KA-33-AU-2002", VehicleType.FourWheeler);
            attendantService.ParkVehicle("KA33-AQ-2003", VehicleType.FourWheeler);
        }
    }
}
