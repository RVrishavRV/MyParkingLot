import React, { useEffect, useState, useRef } from "react";
import ContentHeader from "../../components/ContentHeader";
import { formatDate, getFloorName } from "../../util/seedData";
import { getCurrentParkingFloorStatus  } from  "../../api/adminApi"
import {iFloorData} from "../../util/seedData"




function ParkingFloorView() {
  const [activeFloor, setActiveFloor] = useState(0);
  const [floorData, setFloorData] = useState(iFloorData)
  const currentFloor = floorData[activeFloor];

  const didFetch = useRef(false)

  useEffect(() => {
    const fetchData = async () => {
      if (didFetch.current) return;

      didFetch.current = true;

      const res = await getCurrentParkingFloorStatus();
      setFloorData(res.data || iFloorData);
    };

    fetchData();
  }, []);

  return (
    <div className="cardContent">
      <ContentHeader 
      header={"Parking Floor View"} 
      subtitle={"Visual map of parking slots with live occupancy status"}
      />
      <div style={{ display: "flex", gap: "12px", marginBottom: "24px" }}>
        {floorData.map((floor, index) => (
          <button
            key={floor.floorNumber}
            onClick={() => setActiveFloor(index)}
            style={{
              padding: "12px 18px",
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

      <div style={{ marginBottom: "20px", color: "#555", fontSize: "22px" }}>
        Capacity: <strong>{currentFloor?.capacity}</strong> | Occupied:{" "}
        <strong>{currentFloor?.occupiedSlots}</strong> | Empty:{" "}
        <strong>{currentFloor?.emptySlots}</strong> | Allowed Types:{" "}
        <strong>{currentFloor?.allowedVehicleTypes}</strong>
      </div>
      <div style={{ border: "1px solid #d3d3d3", marginBottom: "10px" }}></div>

      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(4, minmax(120px, 1fr))",
          gap: "16px",
          width: "100%",
        }}
      >
        {currentFloor?.slots?.map((slot) => (
          <SlotBox key={slot.slotNumber} slot={slot} />
        ))}
      </div>
    </div>
  );
}

const SlotBox = ({ slot }) => {
  const isOccupied = slot.isOccupied

  return (
    <div style={{ position: "relative", display: "inline-block", marginBottom: "10px" }}>
      {/* SLOT */}
      <div
        className="slot-box"
        style={{
          padding: "14px",
          borderRadius: "10px",
          textAlign: "center",
          fontWeight: "600",
          cursor: "pointer",
          backgroundColor: isOccupied ? "#ffebee" : "#e8f5e9",
          color: isOccupied ? "#c62828" : "#2e7d32",
          border: `1px solid ${isOccupied ? "#ef9a9a" : "#a5d6a7"}`,
        }}
      >
        S{slot.slotNumber}
      </div>

      {/* TOOLTIP */}
      {isOccupied && (
        <div className="slot-tooltip">
          <div><strong>Vehicle:</strong> {slot.vehicleNumber}</div>
          <div><strong>Type:</strong> {slot.vehicleType}</div>
          <div><strong>In Time:</strong> {formatDate(slot.inTime) ?? "-"}</div>
        </div>
      )}
    </div>
  )
}


export default ParkingFloorView;
