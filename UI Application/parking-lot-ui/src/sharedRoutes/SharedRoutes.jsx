import { Route } from "react-router-dom"
import CheckAvailability from "../pages/shared/CheckAvailability"
import ParkingFloorView from "../pages/shared/ParkingFloorView"
import ActiveParkingList from "../pages/shared/ActiveParkingList"

export const sharedRoutes = (
  <>
    <Route path="checkAvailability" element={<CheckAvailability />} />
    <Route path="parkingFloorView" element={<ParkingFloorView />} />
    <Route path="activeParkingList" element={<ActiveParkingList />} />
  </>
)
