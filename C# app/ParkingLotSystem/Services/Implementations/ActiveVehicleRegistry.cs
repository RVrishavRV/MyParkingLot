using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Services.Interfaces;

namespace ParkingLotSystem.Services.Implementations
{
    public class ActiveVehicleRegistry : IActiveVehicleRegistry
    {
        private readonly Dictionary<string, ParkingTicket> _activeVehicles;

        public ActiveVehicleRegistry()
        {
            _activeVehicles = new Dictionary<string, ParkingTicket>();
        }

        public bool Contains(string vehicleNumber)
        {
            return _activeVehicles.ContainsKey(vehicleNumber);
        }

        public void Add(ParkingTicket ticket)
        {
            if (ticket == null)
            {
                throw new ArgumentNullException(nameof(ticket));
            }

            _activeVehicles[ticket.VehicleNumber] = ticket;
        }

        public ParkingTicket Get(string vehicleNumber)
        {
            if (!_activeVehicles.ContainsKey(vehicleNumber))
            {
                throw new KeyNotFoundException("Vehicle is not currently parked.");
            }

            return _activeVehicles[vehicleNumber];
        }

        public void Remove(string vehicleNumber)
        {
            if (!_activeVehicles.ContainsKey(vehicleNumber))
            {
                throw new KeyNotFoundException("Vehicle is not currently parked.");
            }

            _activeVehicles.Remove(vehicleNumber);
        }

        public IReadOnlyCollection<ParkingTicket> GetAllActiveTickets()
        {
            return _activeVehicles.Values;
        }
    }
}
