import React from "react";
import Banner from "../components/Banner";
import ButtonForm from "../components/ButtonForm";
import "../styles/Register.css";
import "../styles/Motivation.css";
import { useNavigate } from "react-router-dom";
import { useRegister } from "../context/RegisterContext";

function RegisterMotivation() {
  const navigate = useNavigate();
  const { setUserData } = useRegister();

  const handleSelect = (option) => {
    setUserData(prev => ({
      ...prev,
      motivation: option
    }));
    navigate("/registerskills");
  };

  return (
    <div className="page-container">
      <Banner welcomeText="Bem vindos ao" />
      <div className="right-container">
        <div className="form-container motivo-container">
          <h2 className="motivo-title">O que te trouxe aqui?</h2>

          <div className="motivo-grid">
            <div className="motivo-card" onClick={() => handleSelect("Música")}>
              <img src="/IconMusica.png" alt="Música" />
              <span>Música</span>
            </div>
            <div className="motivo-card" onClick={() => handleSelect("Agendamentos")}>
              <img src="/IconAgendar.png" alt="Agendamentos" />
              <span>Agendamentos</span>
            </div>
            <div className="motivo-card" onClick={() => handleSelect("Serviços")}>
              <img src="/IconServicos.png" alt="Serviços" />
              <span>Serviços</span>
            </div>
            <div className="motivo-card" onClick={() => handleSelect("Gerir Eventos")}>
              <img src="/IconEventos.png" alt="Gerir Eventos" />
              <span>Gerir Eventos</span>
            </div>
          </div>

          <div className="btn-motivation">
            <ButtonForm btnName="Voltar" onClick={() => navigate("/registeraddress")} />
          </div>
        </div>
      </div>
    </div>
  );
}

export default RegisterMotivation;
