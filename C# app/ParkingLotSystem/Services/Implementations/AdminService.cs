using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Services.Interfaces;
using ParkingLotSystem.Dtos;


namespace ParkingLotSystem.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IParkingService _parkingService;
        private readonly ITicketService _ticketService;
        private readonly ParkingLot _parkingLot;

        public AdminService(
            IParkingService parkingService,
            ITicketService ticketService,
            ParkingLot parkingLot)
        {
            _parkingLot = parkingLot;
            _ticketService = ticketService;
            _parkingService = parkingService;

        }

        public IReadOnlyCollection<ParkingFloor> GetParkingFloorDetails()
        {
            return _parkingService.GetAllFloors();
        }

        public IReadOnlyCollection<ParkingTicket> GetActiveVehicles()
        {
            return _ticketService.GetActiveTickets();
        }

        public IReadOnlyCollection<ParkingTicket> GetParkingHistory()
        {
            return _ticketService.GetParkingHistory();
        }

        public void AddFloor(
            int floorNumber,
            int capacity,
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            if (_parkingLot.FloorExists(floorNumber))
            {
                throw new InvalidOperationException(
                    $"Floor {floorNumber} already exists.");
            }

            var floor = new ParkingFloor(
                floorNumber,
                capacity,
                allowedVehicleTypes);

            _parkingLot.AddFloor(floor, allowedVehicleTypes);
        }

        public void UpdateFloorCapacity(int floorNumber, int newCapacity)
        {
            var floor = _parkingLot.GetFloorByNumber(floorNumber);

            int occupiedSlots = floor.GetOccupiedSlots().Count;

            if (newCapacity < occupiedSlots)
            {
                throw new InvalidOperationException(
                    "New capacity cannot be less than occupied slots.");
            }

            floor.UpdateCapacity(newCapacity);
        }
        public void UpdateAllowedVehicleTypes(
            int floorNumber,
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            var floor = _parkingLot.GetFloorByNumber(floorNumber);

            if (floor.HasConflictingParkedVehicles(allowedVehicleTypes))
            {
                throw new InvalidOperationException(
                    "Cannot change vehicle types due to parked vehicles.");
            }

            _parkingLot.UpdateAllowedVehicleTypes(
                floorNumber,
                allowedVehicleTypes);
        }

        public IReadOnlyCollection<FloorDetailsDto> GetFloorDetails()
        {
            var floors = _parkingLot.GetAllFloors();

            return floors.Select(floor => new FloorDetailsDto
            {
                FloorNumber = floor.FloorNumber,
                Capacity = floor.Capacity,
                AllowedVehicleTypes = floor.AllowedVehicleTypes.ToList()
            }).ToList();
        }

        public IReadOnlyCollection<ParkingFloorStatusDto> GetCurrentParkingFloorStatus()
        {
            var floors = _parkingLot.GetAllFloors();
            var activeTickets = _ticketService.GetActiveTickets();

            return floors.Select(floor =>
            {
                var occupiedSlots = floor.GetOccupiedSlots();
                var freeSlots = floor.GetFreeSlots();

                var slotDtos = new List<SlotStatusDto>();

                // Occupied slots
                foreach (var slotNumber in occupiedSlots)
                {
                    var ticket = activeTickets
                        .FirstOrDefault(t =>
                            t.FloorNumber == floor.FloorNumber &&
                            t.SlotNumber == slotNumber);

                    slotDtos.Add(new SlotStatusDto
                    {
                        SlotNumber = slotNumber,
                        IsOccupied = true,
                        VehicleNumber = ticket?.VehicleNumber,
                        VehicleType = ticket?.VehicleType,
                        TicketId = ticket?.TicketId,
                        InTime = ticket?.InTime
                    });
                }

                // Empty slots
                foreach (var slotNumber in freeSlots)
                {
                    slotDtos.Add(new SlotStatusDto
                    {
                        SlotNumber = slotNumber,
                        IsOccupied = false,
                        VehicleNumber = null,
                        VehicleType = null,
                        TicketId = null,
                        InTime = null
                    });
                }

                return new ParkingFloorStatusDto
                {
                    FloorNumber = floor.FloorNumber,
                    Capacity = floor.Capacity,
                    OccupiedSlots = occupiedSlots.Count,
                    EmptySlots = freeSlots.Count,
                    AllowedVehicleTypes = floor.AllowedVehicleTypes.ToList(),
                    Slots = slotDtos.OrderBy(s => s.SlotNumber).ToList()
                };
            }).ToList();
        }

        public void UpdateFloorConfiguration(
            int floorNumber,
            int? newCapacity = null,
            IEnumerable<VehicleType>? allowedVehicleTypes = null)
        {
            var floor = _parkingLot.GetFloorByNumber(floorNumber);

            if (newCapacity.HasValue)
            {
                int occupiedSlots = floor.GetOccupiedSlots().Count;

                if (newCapacity.Value < occupiedSlots)
                {
                    throw new InvalidOperationException(
                        "New capacity cannot be less than occupied slots.");
                }

                floor.UpdateCapacity(newCapacity.Value);
            }

            if (allowedVehicleTypes != null)
            {
                if (floor.HasConflictingParkedVehicles(allowedVehicleTypes))
                {
                    throw new InvalidOperationException(
                        "Cannot change vehicle types due to parked vehicles.");
                }

                _parkingLot.UpdateAllowedVehicleTypes(
                    floorNumber,
                    allowedVehicleTypes);
            }
        }

    }
}
