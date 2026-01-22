import React from "react";
import { formatDate, getFloorName } from "../util/seedData";

/**
 * columns = [
 *   { field: "vehicleNumber", header: "Vehicle No", type: "text" },
 *   { field: "inTime", header: "In Time", type: "datetime" },
 *   { field: "status", header: "Status", type: "status" },
 * ]
 *
 * rows = [{...}]
 */

function DataTable({ columns = [], rows = [] }) {
  return (
    <div
      style={{
        overflowY: "auto",
        boxShadow: "0 10px 40px rgba(0,0,0,0.1)",
        border: "1px solid #e1e5e9",
        borderRadius: "8px",
        marginBottom: "20px"
      }}
    >
      <table style={tableStyle}>
        <thead>
          <tr>
            {columns.map((col) => (
              <th key={col.field}>{col.header}</th>
            ))}
          </tr>
        </thead>

        <tbody>
          {rows.length === 0 ? (
            <tr>
              <td colSpan={columns.length} style={emptyCell}>
                No data available
              </td>
            </tr>
          ) : (
            rows.map((row, rowIndex) => (
              <tr key={row.id || rowIndex}>
                {columns.map((col) => (
                  <td key={col.field}>
                    {renderCell(col, row[col.field], row)}
                  </td>
                ))}
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  );
}


const renderCell = (column, value, row) => {
  if (column.render) {
    return column.render(value, row);
  }

  switch (column.type) {
    case "datetime":
      return formatDate(value);

    case "status":
      return <span style={statusBadge}>{value}</span>;

    case "number":
      return value ?? "-";
    case "floorNumber":
      return getFloorName(value);
    
    case "slotNumber":
      return `S${value}`;
      
    default:
      return value ?? "-";
  }
};

const tableStyle = {
  width: "100%",
  borderCollapse: "collapse",
};

const statusBadge = {
  padding: "6px 12px",
  borderRadius: "12px",
  backgroundColor: "#e6f4ea",
  color: "#1e7e34",
  fontWeight: "600",
  fontSize: "14px",
};

const emptyCell = {
  textAlign: "center",
  padding: "20px",
  color: "#777",
};

export default DataTable;
