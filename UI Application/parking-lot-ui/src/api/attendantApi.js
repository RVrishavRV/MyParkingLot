import axiosInstance from "./axiosInstance"

export const parkVehicle = async (payload) => {
  try {
    return await axiosInstance.post("/attendant/park", payload);
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const exitVehicle = async (vehicleNumber) => {
  try {
    return await axiosInstance.post(`/attendant/exit/${vehicleNumber}`);
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const getAvailability = async () => {
  try {
    return await axiosInstance.get("/attendant/availability")
  } catch (error) {
    throw error.response?.data || error;
  }
}

