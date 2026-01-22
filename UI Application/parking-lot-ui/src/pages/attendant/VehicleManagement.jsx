import React, { useState } from "react";
import { useAppData } from "../../context/AppDataContext";
import KPIContainer from "../../components/KPIContainer";
import ContentHeader from "../../components/ContentHeader";
import { parkVehicle, exitVehicle } from "../../api/attendantApi";
import { useToast } from "../../context/ToastContext";

const inputStyle = {
  width: "100%",
  padding: "15px",
  border: "2px solid #e1e5e9",
  borderRadius: "15px",
  fontSize: "16px",
  background: "white",
  boxSizing: "border-box",
};

const submitButtonStyle = {
  background: "linear-gradient(135deg, #667eea 0%, #0c188d 100%)",
  color: "white",
  border: "none",
  padding: "18px",
  borderRadius: "12px",
  fontSize: "18px",
  fontWeight: "600",
  cursor: "pointer",
  transition: "transform 0.2s",
};

function VehicleManagement() {
  const { showToast } = useToast();
  const { availability, loading } = useAppData();
  const [vehicleNumber, setVehicleNumber] = useState("");
  const [vehicleType, setVehicleType] = useState("TwoWheeler");
  const [action, setAction] = useState("park");

  const handleSubmit = async (e) => {
    try {
      e.preventDefault();
      if (action === "park") {
        if (!vehicleNumber || !vehicleType) {
          showToast({
            severity: "info",
            summary: "Missing Information",
            detail: "Vehicle detail is missing",
            life: 2500,
          });

          return;
        }
        const payload = {
          vehicleNumber,
          vehicleType,
        };
        const res = await parkVehicle(payload);
        const floor = res.data.floorNumber
        const slot = res.data.slotNumber
        showToast({
          severity: "success",
          summary: "Vehicle Parked",
          detail: `Vehicle ${vehicleNumber} parked successfully at floor ${floor} - slot ${slot}`,
          life: 2500,
        });
      } else {
        const res = await exitVehicle(vehicleNumber);

        showToast({
          severity: "info",
          summary: "Vehicle Removed",
          detail: `Vehicle ${vehicleNumber} exited successfully`,
          life: 2500,
        });
      }
    } catch (e) {
      console.error("submit failed");
      showToast({
          severity: "error",
          summary: action === 'park' ? "Vehicle Add" : "Vehicle Remove",
          detail: e.Message,
          life: 2500,
        });
    }
  };

  if (loading.availability) {
    return <div>Loading vehicle data...</div>;
  }

  return (
    <div className="cardContent">
      <ContentHeader
        header="Vehicle Management"
        subtitle="Park and remove vehicles, assign slots efficiently"
      />

      <div style={{ display: "flex", marginBottom: "10px" }}>
        <KPIContainer floorData={availability} />
      </div>

      <div
        style={{
          background: "#fff",
          padding: "30px",
          borderRadius: "16px",
          boxShadow: "0 10px 40px rgba(0,0,0,0.1)",
          border: "1px solid #e1e5e9",
        }}
      >
        <h1
          style={{
            fontSize: "3rem",
            marginTop: 0,
            marginBottom: "15px",
            color: "#333",
            textAlign: "center",
          }}
        >
          {action === "park" ? "Park Vehicle" : "Remove Vehicle"}
        </h1>

        <div style={{ textAlign: "center", marginBottom: "30px" }}>
          <button
            style={{
              background:
                action === "park"
                  ? "linear-gradient(135deg, #667eea 0%, #0c188d 100%)"
                  : "#f5f5f7",
              color: action === "park" ? "white" : "#667eea",
              border: "none",
              padding: "12px 24px",
              borderRadius: "25px",
              cursor: "pointer",
              fontSize: "18px",
              marginRight: "10px",
            }}
            onClick={() => setAction("park")}
          >
            Park Vehicle
          </button>

          <button
            style={{
              background:
                action === "remove"
                  ? "linear-gradient(135deg, #667eea 0%, #0c188d 100%)"
                  : "#f5f5f7",
              color: action === "remove" ? "white" : "#667eea",
              border: "none",
              padding: "12px 24px",
              borderRadius: "25px",
              cursor: "pointer",
              fontSize: "18px",
            }}
            onClick={() => setAction("remove")}
          >
            Remove Vehicle
          </button>
        </div>

        <form
          onSubmit={handleSubmit}
          style={{ display: "flex", flexDirection: "column", gap: "24px" }}
        >
          {/* Input Row */}
          <div style={{ display: "flex", gap: "20px", width: "100%" }}>
            {/* Vehicle Number */}
            <div style={{ flex: 1 }}>
              <label
                style={{
                  display: "block",
                  marginBottom: "8px",
                  fontWeight: "600",
                  color: "#333",
                }}
              >
                Vehicle Number *
              </label>
              <input
                type="text"
                value={vehicleNumber}
                onChange={(e) => setVehicleNumber(e.target.value.toUpperCase())}
                placeholder="e.g., DL12AB1234"
                style={inputStyle}
                // required
              />
            </div>

            {/* Vehicle Type */}
            {action === "park" && (
              <div style={{ flex: 1 }}>
                <label
                  style={{
                    display: "block",
                    marginBottom: "8px",
                    fontWeight: "600",
                    color: "#333",
                  }}
                >
                  Vehicle Type *
                </label>
                <select
                  value={vehicleType}
                  onChange={(e) => setVehicleType(e.target.value)}
                  style={inputStyle}
                  // required
                >
                  <option value="TwoWheeler">Two Wheeler (Bike)</option>
                  <option value="FourWheeler">Four Wheeler (Car)</option>
                </select>
              </div>
            )}
          </div>

          {/* Submit Button */}
          <button
            type="submit"
            style={submitButtonStyle}
            onMouseOver={(e) => (e.target.style.transform = "scale(1.02)")}
            onMouseOut={(e) => (e.target.style.transform = "scale(1)")}
          >
            {action === "park" ? "PARK VEHICLE" : "REMOVE VEHICLE"}
          </button>
        </form>
      </div>
    </div>
  );
}

export default VehicleManagement;
