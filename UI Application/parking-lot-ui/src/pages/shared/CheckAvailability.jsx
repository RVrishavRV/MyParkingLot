import React, { useEffect, useState } from "react";
import DataTable from "../../components/DataTable";
import ContentHeader from "../../components/ContentHeader";
import { getFloorName } from "../../util/seedData";
import { useAppData } from "../../context/AppDataContext";

const columns = [
  { field: "slotNumber", header: "Slot No", type: "slotNumber" },
  { field: "allowedType", header: "Vehicle Type", type: "text" },
  { field: "status", header: "Status", type: "status" },
];

function CheckAvailability() {
  const { availability, loading } = useAppData();
  const [activeFloor, setActiveFloor] = useState(0);

  const currentFloor = availability[activeFloor];

  if (loading.availability) {
    return <div>Loading availability...</div>;
  }

  return (
    <div className="cardContent">
      <ContentHeader
        header="Check Availability"
        subtitle="View real-time parking slot availability by floor"
      />

      <div
        style={{
          display: "flex",
          gap: "12px",
          marginBottom: "24px",
        }}
      >
        {availability.map((floor, index) => (
          <button
            key={floor.floorNumber}
            onClick={() => setActiveFloor(index)}
            style={{
              padding: "10px 18px",
              borderRadius: "20px",
              border: "none",
              cursor: "pointer",
              background:
                index === activeFloor
                  ? "linear-gradient(135deg, #667eea 0%, #0c188d 100%)"
                  : "#f1f3f6",
              color: index === activeFloor ? "#fff" : "#333",
              fontWeight: "600",
            }}
          >
            {getFloorName(floor.floorNumber)}
          </button>
        ))}
      </div>

      {/* Summary */}
      <div style={{ marginBottom: "16px", color: "#555" }}>
        Available Slots: <strong>{currentFloor?.slots?.length || 0}</strong> /{" "}
        {currentFloor?.totalCapacity}
      </div>

      {/* Slot table */}
      <DataTable columns={columns} rows={currentFloor?.slots || []} />
    </div>
  );
}

export default CheckAvailability;
