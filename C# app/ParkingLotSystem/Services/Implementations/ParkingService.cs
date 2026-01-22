using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Services.Implementations
{
    public class ParkingService : IParkingService
    {
        private readonly ParkingLot _parkingLot;
        private readonly ITicketService _ticketService;
        private readonly IActiveVehicleRegistry _activeVehicleRegistry;

        public ParkingService(
            ParkingLot parkingLot,
            ITicketService ticketService,
            IActiveVehicleRegistry activeVehicleRegistry)
        {
            _parkingLot = parkingLot ?? throw new ArgumentNullException(nameof(parkingLot));
            _ticketService = ticketService ?? throw new ArgumentNullException(nameof(ticketService));
            _activeVehicleRegistry = activeVehicleRegistry ?? throw new ArgumentNullException(nameof(activeVehicleRegistry));
        }

        public ParkingTicket ParkVehicle(string vehicleNumber, VehicleType vehicleType)
        {
            if (_activeVehicleRegistry.Contains(vehicleNumber))
            {
                throw new InvalidOperationException("Vehicle is already parked.");
            }

            var eligibleFloors = _parkingLot.GetEligibleFloors(vehicleType);

            foreach (var floor in eligibleFloors)
            {
                if (!floor.CanParkVehicle(vehicleType))
                {
                    continue;
                }

                var slot = floor.AllocateSlot(vehicleNumber);

                return _ticketService.CreateTicket(
                    vehicleNumber,
                    vehicleType,
                    floor.FloorNumber,
                    slot.SlotNumber);
            }

            throw new InvalidOperationException("No parking slot available for this vehicle type.");
        }

       
        public ParkingTicket RemoveVehicle(string vehicleNumber)
        {
            if (!_activeVehicleRegistry.Contains(vehicleNumber))
            {
                throw new InvalidOperationException("Vehicle is not currently parked.");
            }

            var ticket = _activeVehicleRegistry.Get(vehicleNumber);

            foreach (var floor in _parkingLot.GetAllFloors())
            {
                if (floor.FloorNumber == ticket.FloorNumber)
                {
                    floor.FreeSlot(ticket.SlotNumber);
                    break;
                }
            }

            return _ticketService.CloseTicket(vehicleNumber);
        }

       
        public IReadOnlyCollection<ParkingFloor> GetAllFloors()
        {
            return _parkingLot.GetAllFloors();
        }
    }
}
