using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Domain.Enums;
using System.Collections.Generic;
using ParkingLotSystem.Dtos;


namespace ParkingLotSystem.Services.Interfaces
{
    public interface IAdminService
    {
        // Observation
        IReadOnlyCollection<ParkingFloor> GetParkingFloorDetails();
        IReadOnlyCollection<ParkingTicket> GetActiveVehicles();
        IReadOnlyCollection<ParkingTicket> GetParkingHistory();

        IReadOnlyCollection<FloorDetailsDto> GetFloorDetails();

        // Configuration (NEW)
        void AddFloor(int floorNumber, int capacity, IEnumerable<VehicleType> allowedVehicleTypes);

        void UpdateFloorCapacity(int floorNumber, int newCapacity);

        void UpdateAllowedVehicleTypes(
            int floorNumber,
            IEnumerable<VehicleType> allowedVehicleTypes);

        IReadOnlyCollection<ParkingFloorStatusDto> GetCurrentParkingFloorStatus();
        
        void UpdateFloorConfiguration(
            int floorNumber,
            int? newCapacity = null,
            IEnumerable<VehicleType>? allowedVehicleTypes = null);
    }
}
