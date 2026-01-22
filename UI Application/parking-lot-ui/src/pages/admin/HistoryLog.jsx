import React, { useEffect, useRef, useState } from "react";
import DataTable from "../../components/DataTable";
import ContentHeader from "../../components/ContentHeader";
import { getHistoryLog } from "../../api/adminApi";
import {iHistoryData} from "../../util/seedData"

const columns = [
  { field: "vehicleNumber", header: "Vehicle No", type: "text" },
  { field: "vehicleType", header: "Vehicle Type", type: "text" },
  { field: "floorNumber", header: "Floor", type: "floorNumber" },
  { field: "slotNumber", header: "Slot", type: "slotNumber" },
  { field: "inTime", header: "In Time", type: "datetime" },
  { field: "outTime", header: "Out Time", type: "datetime" },
  { field: "status", header: "Status", type: "status" },
];

function HistoryLog() {
  const [historyData, setHistoryData] = useState(iHistoryData);

  const didFetch = useRef(false);

  useEffect(() => {
    const fetchData = async () => {
      if (didFetch.current) return;

      didFetch.current = true;

      const res = await getHistoryLog();
      setHistoryData(res.data || iHistoryData);
    };

    fetchData();
  }, []);

  return (
    <div className="cardContent">
      <ContentHeader
        header={"parking History Log"}
        subtitle={"View completed parking tickets and past activity"}
      />

      <DataTable columns={columns} rows={historyData} />
    </div>
  );
}

export default HistoryLog;
