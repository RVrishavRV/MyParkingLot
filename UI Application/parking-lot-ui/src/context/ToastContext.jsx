import { createContext, useContext } from "react";

const ToastContext = createContext(null);

export const ToastProvider = ({ toastRef, children }) => {
  const showToast = (options) => {
    toastRef.current?.show(options);
  };

  return (
    <ToastContext.Provider value={{ showToast }}>
      {children}
    </ToastContext.Provider>
  );
};

export const useToast = () => {
  const ctx = useContext(ToastContext);
  if (!ctx) {
    throw new Error("useToast must be used inside ToastProvider");
  }
  return ctx;
};
