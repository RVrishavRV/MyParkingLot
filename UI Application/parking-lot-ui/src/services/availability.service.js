import { getAvailability } from "../api/attendantApi";
import { iAvailabilityData } from "../util/seedData";

export const fetchAvailability = async () => {
  try {
    const res = await getAvailability();
    const data = res?.data || iAvailabilityData;

    return data.map((floor) => ({
      floorNumber: floor.floorNumber,
      totalCapacity: floor.totalCapacity,
      allowedVehicleTypes: floor.allowedVehicleTypes,
      slots: floor.availableSlots.map((slotNumber) => ({
        slotNumber,
        allowedType: floor.allowedVehicleTypes.join(", "),
        status: "Available",
      })),
    }));
  } catch (error) {
    console.error("fetchAvailability failed", error);
    return iAvailabilityData;
  }
};
