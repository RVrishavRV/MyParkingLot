using ParkingLotSystem.Domain.Enums;

namespace ParkingLot.Api.Models
{
    public class AddFloorRequest
    {
        public int FloorNumber { get; set; }
        public int Capacity { get; set; }
        public List<VehicleType> AllowedVehicleTypes { get; set; } = new();
    }
}
