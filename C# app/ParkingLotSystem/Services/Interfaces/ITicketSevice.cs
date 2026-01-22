using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using System.Collections.Generic;

namespace ParkingLotSystem.Services.Interfaces
{
    public interface ITicketService
    {
        ParkingTicket CreateTicket(
            string vehicleNumber,
            VehicleType vehicleType,
            int floorNumber,
            int slotNumber);

        ParkingTicket CloseTicket(string vehicleNumber);

        IReadOnlyCollection<ParkingTicket> GetActiveTickets();
        IReadOnlyCollection<ParkingTicket> GetParkingHistory();
    }
}
