import { useRef } from "react";
import { Toast } from "primereact/toast";
import Header from "../components/Header";
import Sidebar from "../components/Sidebar";
import { Outlet } from "react-router-dom";
import { ToastProvider } from "../context/ToastContext";
import "primereact/resources/themes/lara-light-indigo/theme.css";
import "primereact/resources/primereact.min.css";
import "primeicons/primeicons.css";


function MainLayout() {
  const toastRef = useRef(null);
  return (
    <div className="app-layout">
      <Header />
      <Toast ref={toastRef} position="top-right" />

      <div className="app-body">
        <Sidebar />
        <main className="app-content">
          <ToastProvider toastRef={toastRef}>
            <Outlet />
          </ToastProvider>
        </main>
      </div>
    </div>
  );
}

export default MainLayout;
