import "../css/landing.css";
import Zeiss_Logo from "../assets/Zeiss_Logo.svg";
import { useNavigate } from "react-router-dom";

function Landing() {
    const navigate = useNavigate();
    
  return (
    <div className="landingPage">
      <div className="logo">
        <img src={Zeiss_Logo} alt="Logo"/>
      </div>

      <div className="landing">
        <div className="left">
          <h1>Parking Lot System</h1>
          <p>
            Manage parking slots efficiently and track vehicle movement using a
            simple parking lot system.
          </p>
        </div>

        <div className="right">
          <h1 className="login">Login As</h1>
          <button onClick={() => navigate("/admin/activeParkingList")}>Admin</button>
          <button onClick={() => navigate("/attendant/vehicleManagement")}>Attendant</button>
        </div>
      </div>
    </div>
  );
}

export default Landing;
