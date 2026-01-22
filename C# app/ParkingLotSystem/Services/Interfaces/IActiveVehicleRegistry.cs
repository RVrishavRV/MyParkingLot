using ParkingLotSystem.Domain.Models;

namespace ParkingLotSystem.Services.Interfaces
{
    public interface IActiveVehicleRegistry
    {
        bool Contains(string vehicleNumber);
        void Add(ParkingTicket ticket);
        ParkingTicket Get(string vehicleNumber);
        void Remove(string vehicleNumber);
        IReadOnlyCollection<ParkingTicket> GetAllActiveTickets();
    }
}
