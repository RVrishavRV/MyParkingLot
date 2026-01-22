using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly IActiveVehicleRegistry _activeVehicleRegistry;
        private readonly List<ParkingTicket> _parkingHistory;

        public TicketService(IActiveVehicleRegistry activeVehicleRegistry)
        {
            _activeVehicleRegistry = activeVehicleRegistry 
                ?? throw new ArgumentNullException(nameof(activeVehicleRegistry));

            _parkingHistory = new List<ParkingTicket>();
        }

        public ParkingTicket CreateTicket(
            string vehicleNumber,
            VehicleType vehicleType,
            int floorNumber,
            int slotNumber)
        {
            var ticket = new ParkingTicket(
                vehicleNumber,
                vehicleType,
                floorNumber,
                slotNumber);

            _activeVehicleRegistry.Add(ticket);
            return ticket;
        }

        public ParkingTicket CloseTicket(string vehicleNumber)
        {
            if (!_activeVehicleRegistry.Contains(vehicleNumber))
            {
                throw new InvalidOperationException("Vehicle is not currently parked.");
            }

            var ticket = _activeVehicleRegistry.Get(vehicleNumber);
            ticket.CloseTicket();

            _activeVehicleRegistry.Remove(vehicleNumber);
            _parkingHistory.Add(ticket);

            return ticket;
        }

        public IReadOnlyCollection<ParkingTicket> GetActiveTickets()
        {
            return _activeVehicleRegistry.GetAllActiveTickets();
        }

        public IReadOnlyCollection<ParkingTicket> GetParkingHistory()
        {
            return _parkingHistory.AsReadOnly();
        }
    }
}
