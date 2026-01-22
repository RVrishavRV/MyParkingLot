import React from "react";
import { getFloorName } from "../util/seedData";

function KPI({ floor, floorName, availableSlots, totalCapacity, allowedTypes }) {
  return (
    <div
      style={{
        background: "linear-gradient(135deg, #667eea 0%, #0c188d 100%)",
        color: "white",
        padding: "8px",
        borderRadius: "12px",
        textAlign: "center",
        margin: "4px",
        minWidth: "200px",
        maxWidth: "250px"
      }}
    >
      <h3 style={{ margin: "0 0 0 0", fontSize: "1.2rem" }}>{getFloorName(floor)}</h3>
      <div
        style={{ fontSize: "2rem", fontWeight: "bold", marginBottom: "5px" }}
      >
        {availableSlots}/{totalCapacity}
      </div>
      <div style={{ fontSize: "0.9rem", opacity: 0.9 }}>
        {allowedTypes?.join(", ")}
      </div>
    </div>
  );
}

export default KPI;

