using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Dtos;

namespace ParkingLotSystem.Services.Interfaces
{
    public interface IAttendantService
    {
        ParkingTicket ParkVehicle(string vehicleNumber, VehicleType vehicleType);
        ParkingTicket RemoveVehicle(string vehicleNumber);
        IReadOnlyCollection<FloorAvailabilityDto> GetAvailability();
    }
}
