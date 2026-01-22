import React, { useEffect, useRef, useState } from "react";
import ContentHeader from "../../components/ContentHeader";
import DataTable from "../../components/DataTable";
import {
  addNewFloor,
  getFloorDetails,
  updateFloorConfig,
} from "../../api/adminApi";
import { iFloorDetails } from "../../util/seedData";
import { useToast } from "../../context/ToastContext";

const VEHICLE_TYPES = ["TwoWheeler", "FourWheeler"];


function ConfigureFloors() {
  const { showToast } = useToast();
  const didFetch = useRef(false);
  const [floors, setFloors] = useState(iFloorDetails);
  const [editRowId, setEditRowId] = useState(null);

  
const handleApiError = (error, fallbackMsg) => {
  showToast({
    severity: "error",
    summary: "Operation Failed",
    detail: error?.Message || fallbackMsg,
    life: 3000,
  });
};


  const updateRow = (floor, field, value) => {
    setFloors((prev) =>
      prev.map((row) =>
        row.floorNumber === floor ? { ...row, [field]: value } : row,
      ),
    );
  };

  const toggleVehicleType = (floor, type) => {
    setFloors((prev) =>
      prev.map((row) =>
        row.floorNumber === floor
          ? {
              ...row,
              allowedVehicleTypes: row.allowedVehicleTypes.includes(type)
                ? row.allowedVehicleTypes.filter((t) => t !== type)
                : [...row.allowedVehicleTypes, type],
            }
          : row,
      ),
    );
  };

  const handleDeleteRow = (floorNumber) => {
    setFloors((prev) => prev.filter((f) => f.floorNumber !== floorNumber));
  };

  const addNewRow = () => {
    const nextFloor = floors.length;
    if (editRowId === nextFloor - 1) return;
    setFloors([
      ...floors,
      {
        id: "tempId",
        floorNumber: nextFloor,
        capacity: 0,
        allowedVehicleTypes: [],
      },
    ]);
    setEditRowId(nextFloor);
  };

  const handleSave = async (e, floor) => {
    e.preventDefault();

    try {
      const newFloor = floors.find((x) => x.floorNumber === floor);

      if (newFloor.id === "tempId") {
        const payload = { ...newFloor };

        await addNewFloor(payload);

        showToast({
          severity: "success",
          summary: "Floor Added",
          detail: "Floor added successfully",
          life: 2500,
        });
      } else {
        const payload = {
          newCapacity: newFloor?.capacity,
          allowedVehicleTypes: newFloor?.allowedVehicleTypes,
        };

        await updateFloorConfig(floor, payload);

        showToast({
          severity: "success",
          summary: "Configuration Updated",
          detail: "Floor configuration updated successfully",
          life: 2500,
        });
      }

      const res = await getFloorDetails();
      setFloors(res.data || iFloorDetails);
      setEditRowId(null);
    } catch (error) {
      handleApiError(error, "Failed to save floor configuration");
    }
  };

  const columns = [
    {
      field: "floorNumber",
      header: "Floor",
      type: "floorNumber",
    },
    {
      field: "capacity",
      header: "Capacity",
      render: (value, row) =>
        editRowId === row.floorNumber ? (
          <input
            type="number"
            value={value}
            onChange={(e) =>
              updateRow(row.floorNumber, "capacity", +e.target.value)
            }
            style={inputStyle}
          />
        ) : (
          value
        ),
    },
    {
      field: "allowedVehicleTypes",
      header: "Allowed Vehicle Types",
      render: (value, row) =>
        editRowId === row.floorNumber ? (
          <div style={{ display: "flex", gap: "12px" }}>
            {VEHICLE_TYPES.map((type) => (
              <label key={type}>
                <input
                  type="checkbox"
                  checked={value.includes(type)}
                  onChange={() => toggleVehicleType(row.floorNumber, type)}
                />{" "}
                {type}
              </label>
            ))}
          </div>
        ) : (
          value?.join(", ")
        ),
    },
    {
      field: "actions",
      header: "Actions",
      render: (_, row) =>
        editRowId === row.floorNumber ? (
          <div style={{ display: "flex", alignItems: "center", gap: "10px" }}>
            <button
              onClick={(e) => handleSave(e, row.floorNumber)}
              style={saveBtn}
            >
              {row.id === "tempId" ? "Add" : "Save"}
            </button>
            {row.id === "tempId" && (
              <button
                onClick={() => handleDeleteRow(row.floorNumber)}
                style={deleteBtn}
              >
                Delete
              </button>
            )}
          </div>
        ) : (
          <button onClick={() => setEditRowId(row.floorNumber)} style={editBtn}>
            Edit
          </button>
        ),
    },
  ];

  useEffect(() => {
    const fetchData = async () => {
      if (didFetch.current) return;
      didFetch.current = true;

      try {
        const res = await getFloorDetails();
        setFloors(res.data || iFloorDetails);
      } catch (error) {
        handleApiError(error, "Failed to load floor details");
      }
    };

    fetchData();
  }, []);

  return (
    <div className="cardContent">
      <ContentHeader
        header="Configure Floor Rules"
        subtitle={"Configure floor, capacity and allowed vehicle types"}
      />

      <div>
        <DataTable columns={columns} rows={floors} />

        <button onClick={addNewRow} style={addBtn}>
          + Add New Row
        </button>
      </div>
    </div>
  );
}

const inputStyle = {
  width: "80px",
  padding: "6px",
  borderRadius: "6px",
  border: "1px solid #ccc",
};

const editBtn = {
  padding: "6px 12px",
  borderRadius: "6px",
  border: "none",
  background: "linear-gradient(135deg, #667eea 0%, #0c188d 100%)",
  color: "#fff",
  cursor: "pointer",
};

const saveBtn = {
  ...editBtn,
  background: "#2e7d32",
};

const deleteBtn = {
  ...editBtn,
  background: "#c83535",
};

const addBtn = {
  marginTop: "16px",
  padding: "10px 16px",
  borderRadius: "8px",
  border: "none",
  background: "linear-gradient(135deg, #667eea 0%, #0c188d 100%)",
  color: "#fff",
  fontWeight: "600",
  cursor: "pointer",
};

export default ConfigureFloors;
