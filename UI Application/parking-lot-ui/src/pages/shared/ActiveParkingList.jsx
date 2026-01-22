import React, { useRef, useState, useEffect } from "react";
import DataTable from "../../components/DataTable";
import ContentHeader from "../../components/ContentHeader";
import { getActiveParkingList } from "../../api/adminApi";
import { iActiveParkingData } from "../../util/seedData";

const columns = [
  { field: "vehicleNumber", header: "Vehicle No", type: "text" },
  { field: "vehicleType", header: "Vehicle Type", type: "text" },
  { field: "floorNumber", header: "Floor", type: "floorNumber" },
  { field: "slotNumber", header: "Slot", type: "slotNumber" },
  { field: "inTime", header: "In Time", type: "datetime" },
  { field: "status", header: "Status", type: "status" },
];

function ActiveParkingList() {
  const [parkingData, setParkingData] = useState(iActiveParkingData);
  const didFetch = useRef(false);

  useEffect(() => {
    const fetchData = async () => {
      if (didFetch.current) return;

      didFetch.current = true;

      const res = getActiveParkingList();
      setParkingData(res.data || iActiveParkingData);
    };

    fetchData();
  }, []);

  return (
    <div className="cardContent">
      <ContentHeader
        header={"Active Parking List"}
        subtitle={"List of all vehicles currently parked"}
      />

      <DataTable columns={columns} rows={parkingData} />
    </div>
  );
}

export default ActiveParkingList;
