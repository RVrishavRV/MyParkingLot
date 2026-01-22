using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using System.Collections.Generic;

namespace ParkingLotSystem.Services.Interfaces
{
    public interface IParkingService
    {
        ParkingTicket ParkVehicle(string vehicleNumber, VehicleType vehicleType);
        ParkingTicket RemoveVehicle(string vehicleNumber);

        IReadOnlyCollection<ParkingFloor> GetAllFloors();
    }
}
