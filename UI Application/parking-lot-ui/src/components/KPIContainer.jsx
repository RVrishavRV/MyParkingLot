import React, { useEffect, useRef, useState } from "react";
import KPI from "./KPI";

const KPIContainer = ({ floorData }) => {
  return (
    <div
      style={{
        display: "grid",
        gridTemplateColumns: "repeat(5, minmax(0, 1fr))",
        gap: "10px",
        position: "relative",
      }}
    >
      {floorData.map((floor, index) => (
        <div key={index} style={{ scrollSnapAlign: "start", flexShrink: 0 }}>
          <KPI
            floor={floor.floorNumber}
            floorName={floor.floorName}
            availableSlots={floor.slots.length}
            totalCapacity={floor.totalCapacity}
            allowedTypes={floor?.allowedVehicleTypes}
          />
        </div>
      ))}
    </div>
  );
};

export default KPIContainer;
