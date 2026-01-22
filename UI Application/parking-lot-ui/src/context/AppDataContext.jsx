import React, { createContext, useContext, useEffect, useState } from "react";
import { fetchAvailability } from "../services/availability.service";

const AppDataContext = createContext(null);

export const AppDataProvider = ({ children }) => {
  const [availability, setAvailability] = useState([]);

  const [loading, setLoading] = useState({});
  const [error, setError] = useState(null);

  useEffect(() => {
    loadAvailability();
  }, []);

  const loadAvailability = async () => {
    setLoading((prev) => ({ ...prev, availability: true }));
    try {
      const data = await fetchAvailability();
      setAvailability(data);
    } catch (err) {
      setError(err);
    } finally {
      setLoading((prev) => ({ ...prev, availability: false }));
    }
  };

  return (
    <AppDataContext.Provider
      value={{
        availability,

        loading,
        error,

        refreshAvailability: loadAvailability,
      }}
    >
      {children}
    </AppDataContext.Provider>
  );
};

export const useAppData = () => {
  const ctx = useContext(AppDataContext);
  if (!ctx) {
    throw new Error("useAppData must be used inside AppDataProvider");
  }
  return ctx;
};
