using System;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Dtos;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Services.Implementations
{
    public class AttendantService : IAttendantService
    {
        private readonly IParkingService _parkingService;
        private readonly ParkingLot _parkingLot;

        public AttendantService(IParkingService parkingService,
        ParkingLot parkingLot)
        {
            _parkingLot = parkingLot;
            _parkingService = parkingService;
        }

        public ParkingTicket ParkVehicle(string vehicleNumber, VehicleType vehicleType)
        {
            return _parkingService.ParkVehicle(vehicleNumber, vehicleType);
        }

        public ParkingTicket RemoveVehicle(string vehicleNumber)
        {
            return _parkingService.RemoveVehicle(vehicleNumber);
        }

        public IReadOnlyCollection<FloorAvailabilityDto> GetAvailability()
        {
            var floors = _parkingLot.GetAllFloors();

            return floors.Select(floor =>
            {
                var freeSlots = floor.GetFreeSlots();

                return new FloorAvailabilityDto
                {
                    FloorNumber = floor.FloorNumber,
                    TotalCapacity = floor.Capacity,
                    AllowedVehicleTypes = floor.AllowedVehicleTypes.ToList(),
                    AvailableSlotsCount = freeSlots.Count,
                    AvailableSlots = freeSlots.OrderBy(s => s).ToList()
                };
            }).ToList();
        }

    }
}
