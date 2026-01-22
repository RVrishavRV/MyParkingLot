import logo from "../assets/Zeiss_logo.png";
import exit from "../assets/exit.png";
import user from "../assets/user.png";
import { useLocation, useNavigate } from "react-router-dom";

function Header() {
  const navigate = useNavigate();
  const location = useLocation();
  const isAdminPage = location.pathname.includes("/admin");

  return (
    <header
      style={{
        height: "70px",
        display: "flex",
        alignItems: "center",
        justifyContent: "space-between",
        padding: "5px 20px",
        boxShadow: "0 2px 4px #828282",
        zIndex: 100,
        background: "#fff",
      }}
    >
      <div style={{ display: "flex", alignItems: "center", gap: "12px", marginLeft: "10px" }}>
        <img src={logo} alt="Logo" style={{ height: "48px", width: "auto" }} />
        <h2 style={{ margin: 0, fontSize: "26px" }}>Parking Lot System</h2>
      </div>

      <div
        style={{
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          gap: "20px",
          marginRight: "10px",
        }}
      >
        <div
          style={{
            display: "flex",
            alignItems: "center",
            gap: "6px",
            cursor: "pointer",
          }}
        >
          <img
            src={user}
            alt="User"
            style={{ height: "28px", width: "auto" }}
          />
          <span style={{fontSize: "22px"}}>{isAdminPage ? "Admin" : "Attendant"}</span>
        </div>

        <div
          style={{
            display: "flex",
            alignItems: "center",
            gap: "6px",
            cursor: "pointer",
          }}
          onClick={() => navigate("/")}
        >
          <img
            src={exit}
            alt="Exit"
            style={{ height: "28px", width: "auto" }}
          />
          <span style={{fontSize: "18px"}}>Home</span>
        </div>
      </div>
    </header>
  );
}

export default Header;
