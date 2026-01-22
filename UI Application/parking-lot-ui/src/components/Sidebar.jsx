import { useLocation, useNavigate } from "react-router-dom";
import { getSideMenuList } from "../util/seedData";
import {
  checkAvailability,
  vehicleManagement,
  floorView,
  listView,
  history,
  configure
} from "../assets";

const icons = {
  checkAvailability,
  vehicleManagement,
  floorView,
  listView,
  history,
  configure
};

function Sidebar() {
  const location = useLocation();
  const isAdminPage = location.pathname.includes("/admin");
  const navigate = useNavigate();
  const menuList = getSideMenuList(isAdminPage, icons);
  return (
    <aside className="sidebar">
      <ul style={{ listStyle: "none", padding: 0 }}>
        {menuList.map((item) => {
          const isActive = location.pathname.includes(item.name);
          return (
            <li
              key={item.id}
              style={{
                marginBottom: "15px",
                height: isActive ? "50px" : "45px",
                width: "auto",
                display: "flex",
                alignItems: "center",
                padding: "12px 18px",
                borderRadius: "10px",
                cursor: "pointer",
                background: isActive
                  ? "linear-gradient(135deg, #667eea 0%, #0c188d 100%)"
                  : "transparent",
                color: isActive ? "white" : "black",
                boxShadow: isActive ? "0 4px 16px rgba(0,0,0,0.2)" : "none",
                transition: "transform all 3s ease",
              }}
              onClick={() =>
                navigate(
                  `/${isAdminPage ? "admin" : "attendant"}/${item?.path}`,
                )
              }
            >
              <img
                style={{
                  marginRight: "12px",
                  height: "35px",
                  width: "35px",
                }}
                src={item?.icon}
              />
              <span>{item?.label}</span>
            </li>
          );
        })}
      </ul>
    </aside>
  );
}

export default Sidebar;
