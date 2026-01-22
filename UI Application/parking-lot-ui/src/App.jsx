import Landing from "./pages/Landing";
import MainLayout from "./layout/MainLayout";
import { BrowserRouter, Route, Routes, Navigate } from "react-router-dom";
import VehicleManagement from "./pages/attendant/VehicleManagement"
import HistoryLog from "./pages/admin/HistoryLog";
import ConfigureFloors from "./pages/admin/ConfigureFloors";
import { sharedRoutes } from "./sharedRoutes/SharedRoutes";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Landing page */}
        <Route path="/" element={<Landing />} />

       
        {/* ADMIN ROUTES */}
        <Route path="/admin" element={<MainLayout />}>
          <Route index element={<Navigate to="activeParkingList" replace />} />
          <Route path="historyLog" element={<HistoryLog />} />
          <Route path="configureFloors" element={<ConfigureFloors />} />

           {sharedRoutes}
        </Route>

        {/* ATTENDANT ROUTES */}
        <Route path="/attendant" element={<MainLayout />}>
          <Route index element={<Navigate to="vehicleManagement" replace />} />
          <Route path="vehicleManagement" element={<VehicleManagement />} />
          {sharedRoutes}
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
