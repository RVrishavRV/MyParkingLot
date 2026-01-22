using System;
using System.Collections.Generic;
using ParkingLotSystem.Domain.Enums;

namespace ParkingLotSystem.Domain.Models
{
    public class ParkingLot
    {
        private readonly List<ParkingFloor> _floors;
        private readonly Dictionary<VehicleType, List<ParkingFloor>> _floorsByVehicleType;

        public ParkingLot()
        {
            _floors = new List<ParkingFloor>();
            _floorsByVehicleType = new Dictionary<VehicleType, List<ParkingFloor>>();
        }

        // -------------------------
        // Floor Registration
        // -------------------------

        public void AddFloor(ParkingFloor floor, IEnumerable<VehicleType> allowedVehicleTypes)
        {
            if (floor == null)
            {
                throw new ArgumentNullException(nameof(floor));
            }

            _floors.Add(floor);

            foreach (var vehicleType in allowedVehicleTypes)
            {
                if (!_floorsByVehicleType.ContainsKey(vehicleType))
                {
                    _floorsByVehicleType[vehicleType] = new List<ParkingFloor>();
                }

                _floorsByVehicleType[vehicleType].Add(floor);
            }
        }

        // -------------------------
        // Lookup Operations
        // -------------------------

        public IReadOnlyList<ParkingFloor> GetAllFloors()
        {
            return _floors.AsReadOnly();
        }

        public IReadOnlyList<ParkingFloor> GetEligibleFloors(VehicleType vehicleType)
        {
            if (!_floorsByVehicleType.ContainsKey(vehicleType))
            {
                return new List<ParkingFloor>();
            }

            return _floorsByVehicleType[vehicleType].AsReadOnly();
        }

        public bool FloorExists(int floorNumber)
        {
            return _floors.Any(f => f.FloorNumber == floorNumber);
        }

        public ParkingFloor GetFloorByNumber(int floorNumber)
        {
            var floor = _floors.FirstOrDefault(
                f => f.FloorNumber == floorNumber);

            if (floor == null)
            {
                throw new InvalidOperationException(
                    $"Floor {floorNumber} not found.");
            }

            return floor;
        }

        public void UpdateAllowedVehicleTypes(
            int floorNumber,
            IEnumerable<VehicleType> allowedVehicleTypes)
        {
            var floor = GetFloorByNumber(floorNumber);

            // Remove old mappings
            foreach (var entry in _floorsByVehicleType.Values)
            {
                entry.Remove(floor);
            }

            // Add new mappings
            foreach (var vehicleType in allowedVehicleTypes)
            {
                if (!_floorsByVehicleType.ContainsKey(vehicleType))
                {
                    _floorsByVehicleType[vehicleType] = new List<ParkingFloor>();
                }

                _floorsByVehicleType[vehicleType].Add(floor);
            }

            floor.UpdateAllowedVehicleTypes(allowedVehicleTypes);
        }


    }
}
