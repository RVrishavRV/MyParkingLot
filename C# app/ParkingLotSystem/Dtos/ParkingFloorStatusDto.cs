using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Dtos
{
    public class ParkingFloorStatusDto
    {
        public int FloorNumber { get; set; }

        public int Capacity { get; set; }

        public int OccupiedSlots { get; set; }

        public int EmptySlots { get; set; }

        public List<VehicleType> AllowedVehicleTypes { get; set; } = new();

        public List<SlotStatusDto> Slots { get; set; } = new();
    }
}
