import axiosInstance from "./axiosInstance";

export const getHistoryLog = async () => {
  try {
    return await axiosInstance.get("/admin/history");
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const getActiveParkingList = async () => {
  try {
    return await axiosInstance.get("/admin/active");
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const getFloorDetails = async () => {
  try {
    return await axiosInstance.get("/admin/floorDetails");
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const addNewFloor = async (payload) => {
  try {
    return await axiosInstance.post("/admin/addFloors", payload);
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const updateFloorCapacity = async (floorNumber, payload) => {
  try {
    return await axiosInstance.put(
      `/admin/updateFloors/capacity/${floorNumber}`,
      payload
    );
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const updateFloorVehicleType = async (floorNumber, payload) => {
  try {
    return await axiosInstance.put(
      `/admin/updateFloorVehicleType/${floorNumber}`,
      payload
    );
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const getCurrentParkingFloorStatus = async () => {
  try {
    return await axiosInstance.get("/admin/currentParkingFloorStatus");
  } catch (error) {
    throw error.response?.data || error;
  }
};

export const updateFloorConfig = async (floorNumber, payload) => {
  try {
    return await axiosInstance.put(
      `/admin/floorConfigUpdate/${floorNumber}`,
      payload
    );
  } catch (error) {
    throw error.response?.data || error;
  }
};
