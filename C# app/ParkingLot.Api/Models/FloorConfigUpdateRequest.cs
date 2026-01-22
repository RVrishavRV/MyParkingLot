using ParkingLotSystem.Domain.Enums;

public class FloorConfigUpdateRequest
{
    public int? NewCapacity { get; set; }
    public List<VehicleType>? AllowedVehicleTypes { get; set; }
}