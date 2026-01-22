using System;
using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Domain.Models
{
    public class ParkingTicket
    {
        public Guid TicketId { get; }
        public string VehicleNumber { get; }
        public VehicleType VehicleType { get; }
        public int FloorNumber { get; }
        public int SlotNumber { get; }
        public DateTime InTime { get; }
        public DateTime? OutTime { get; private set; }
        public TicketStatus Status { get; private set; }


        public ParkingTicket(
            string vehicleNumber,
            VehicleType vehicleType,
            int floorNumber,
            int slotNumber)
        {
            TicketId = Guid.NewGuid();
            VehicleNumber = vehicleNumber;
            VehicleType = vehicleType;
            FloorNumber = floorNumber;
            SlotNumber = slotNumber;
            InTime = DateTime.Now;
            Status = TicketStatus.Active;
        }

        public void CloseTicket()
        {
            OutTime = DateTime.Now;
            Status = TicketStatus.Closed;
        }
    }
}
