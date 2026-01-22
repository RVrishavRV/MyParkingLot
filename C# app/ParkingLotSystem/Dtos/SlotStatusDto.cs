using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Dtos
{
    public class SlotStatusDto
    {
        public int SlotNumber { get; set; }

        public bool IsOccupied { get; set; }

        public string? VehicleNumber { get; set; }

        public VehicleType? VehicleType { get; set; }

        public Guid? TicketId { get; set; }

        public DateTime? InTime { get; set; }
    }
}
