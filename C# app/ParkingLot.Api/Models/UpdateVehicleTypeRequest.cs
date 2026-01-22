using ParkingLotSystem.Domain.Enums;
namespace ParkingLot.Api.Models
{
    public class UpdateVehicleTypesRequest
    {
        public List<VehicleType> AllowedVehicleTypes { get; set; } = new();
    }
}
