import React, { useState } from "react";
import Banner from "../components/Banner";
import TextInput from "../components/TextInput";
import ButtonForm from "../components/ButtonForm";
import "../styles/Register.css";
import { useNavigate } from "react-router-dom";
import { useRegister } from "../context/RegisterContext";
import ToastAlert from "../components/ToastAlert";

function RegisterAddress() {
  const navigate = useNavigate();
  const { setUserData } = useRegister();

  const [toast, setToast] = useState({ message: "", type: "error", show: false });

  const [postcode, setPostcode] = useState("");
  const [error, setError] = useState("");
  

  const handleNext = () => {
    if (!postcode) {
      setToast({ message: "Preencha o código postal", type: "error", show: true });
      return;
    }

    const postalCodeRegex = /^[0-9]{4}-[0-9]{3}$/;
    if (!postalCodeRegex.test(postcode)) {
       setToast({ message: "O código postal deve estar no formato XXXX-XXX.", type: "error", show: true });
      return;
    }

    setError("");

    setUserData((prev) => ({
      ...prev,
      postalCode: postcode,
    }));

    navigate("/registermotivation");
  };

  return (
    <div className="page-container">

      {toast.show && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast({ ...toast, show: false })}
        />
      )}
      
      <Banner welcomeText="Bem vindos ao" />
      <div className="right-container">
        <div className="form-container">
          <h2 className="title-register">Dados Pessoais</h2>
          
          {error && <p className="field-error">{error}</p>}
          <TextInput placeholder="Código Postal" value={postcode} onChange={(e) => setPostcode(e.target.value)} />

          <div className="register-section">
            <div className="btn-register">
              <ButtonForm btnName="Voltar" onClick={() => navigate("/register")} />
            </div>
            <div className="btn-register">
              <ButtonForm btnName="Seguinte" onClick={handleNext} />
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default RegisterAddress;
