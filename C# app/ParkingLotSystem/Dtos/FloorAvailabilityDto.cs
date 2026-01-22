using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Dtos
{
    public class FloorAvailabilityDto
    {
        public int FloorNumber { get; set; }
        public int TotalCapacity { get; set; }

        public List<VehicleType> AllowedVehicleTypes { get; set; } = new();

        public int AvailableSlotsCount { get; set; }
        public List<int> AvailableSlots { get; set; } = new();
    }
}
