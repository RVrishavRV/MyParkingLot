using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Domain.Models
{
    public class ParkingFloor
    {
        public int FloorNumber { get; }
        public int Capacity { get; set; }
        public IReadOnlyCollection<VehicleType> AllowedVehicleTypes
            => _allowedVehicleTypes.ToList().AsReadOnly();

        private readonly HashSet<VehicleType> _allowedVehicleTypes;
        private readonly HashSet<int> _freeSlots;
        private readonly Dictionary<int, ParkingSlot> _occupiedSlots;

        public ParkingFloor(
            int floorNumber,
            int capacity,
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            FloorNumber = floorNumber;
            Capacity = capacity;

            _allowedVehicleTypes = new HashSet<VehicleType>(allowedVehicleTypes);
            _freeSlots = new HashSet<int>();
            _occupiedSlots = new Dictionary<int, ParkingSlot>();

            InitializeSlots();
        }

        private void InitializeSlots()
        {
            for (int i = 1; i <= Capacity; i++)
            {
                _freeSlots.Add(i);
            }
        }

        public bool CanParkVehicle(VehicleType vehicleType)
        {
            return _allowedVehicleTypes.Contains(vehicleType) && _freeSlots.Count > 0;
        }

        public ParkingSlot AllocateSlot(string vehicleNumber)
        {
            if (_freeSlots.Count == 0)
            {
                throw new InvalidOperationException("No free slots available on this floor.");
            }

            int slotNumber = GetAnyFreeSlot();

            var slot = new ParkingSlot(slotNumber);
            slot.Occupy(vehicleNumber);

            _freeSlots.Remove(slotNumber);
            _occupiedSlots.Add(slotNumber, slot);

            return slot;
        }

        public void FreeSlot(int slotNumber)
        {
            if (!_occupiedSlots.ContainsKey(slotNumber))
            {
                throw new InvalidOperationException("Slot is not occupied.");
            }

            _occupiedSlots[slotNumber].Vacate();
            _occupiedSlots.Remove(slotNumber);
            _freeSlots.Add(slotNumber);
        }

        private int GetAnyFreeSlot()
        {
            foreach (var slot in _freeSlots)
            {
                return slot;
            }

            throw new InvalidOperationException("No free slot found.");
        }

        public IReadOnlyCollection<int> GetFreeSlots() => _freeSlots;
        public IReadOnlyCollection<int> GetOccupiedSlots() => _occupiedSlots.Keys;

        public void UpdateCapacity(int newCapacity)
        {
            if (newCapacity > Capacity)
            {
                for (int i = Capacity + 1; i <= newCapacity; i++)
                {
                    _freeSlots.Add(i);
                }
            }

            Capacity = newCapacity;
        }

        public bool HasConflictingParkedVehicles(
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            return !_allowedVehicleTypes
                .Intersect(allowedVehicleTypes)
                .Any()
                && _occupiedSlots.Count > 0;
        }
        public void UpdateAllowedVehicleTypes(
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            _allowedVehicleTypes.Clear();
            foreach (var type in allowedVehicleTypes)
            {
                _allowedVehicleTypes.Add(type);
            }
        }



    }
}
