using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Dtos
{
    public class FloorDetailsDto
    {
        public int FloorNumber { get; set; }

        public int Capacity { get; set; }

        public List<VehicleType> AllowedVehicleTypes { get; set; } = new();
    }
}
