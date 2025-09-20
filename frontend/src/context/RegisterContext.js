import React, { createContext, useContext, useState } from "react";

const RegisterContext = createContext();

export const RegisterProvider = ({ children }) => {
  const [userData, setUserData] = useState({
    username: "",
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    idade: 0,
    postalCode: "",
    motivation: "",
    skill: "",
  });

  return (
    <RegisterContext.Provider value={{ userData, setUserData }}>
      {children}
    </RegisterContext.Provider>
  );
};

export const useRegister = () => useContext(RegisterContext);