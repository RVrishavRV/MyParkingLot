namespace ParkingLotSystem.Domain.Models
{
    public class ParkingSlot
    {
        public int SlotNumber { get; }
        public bool IsOccupied { get; private set; }
        public string? ParkedVehicleNumber { get; private set; }

        public ParkingSlot(int slotNumber)
        {
            SlotNumber = slotNumber;
            IsOccupied = false;
        }

        public void Occupy(string vehicleNumber)
        {
            IsOccupied = true;
            ParkedVehicleNumber = vehicleNumber;
        }

        public void Vacate()
        {
            IsOccupied = false;
            ParkedVehicleNumber = null;
        }
    }
}
