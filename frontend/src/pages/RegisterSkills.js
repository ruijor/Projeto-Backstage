import React, { useState } from "react";
import Banner from "../components/Banner";
import ButtonForm from "../components/ButtonForm";
import "../styles/Register.css";
import "../styles/Skills.css";
import { useNavigate } from "react-router-dom";
import { useRegister } from "../context/RegisterContext";
import { registerUser } from "../utils/services";
import ToastAlert from "../components/ToastAlert";

function RegisterSkills() {
  const navigate = useNavigate();
  const [isOpen, setIsOpen] = useState(false);
  const [selected, setSelected] = useState(null);
  const { userData, setUserData } = useRegister();
  const [toast, setToast] = useState({ message: "", type: "error", show: false });

  const [error, setError] = useState("");
  const [showError, setShowError] = useState(false);

  const options = [
    { label: "Violino", icon: "🎻" },
    { label: "Viola", icon: "🎻" },
    { label: "Violoncelo", icon: "🎻" },
    { label: "Contrabaixo", icon: "🎻" },
    { label: "Harpa", icon: "🎼" },
    { label: "Guitarra", icon: "🎸" },
    { label: "Guitarra Acustica", icon: "🎸" },
    { label: "Cavaquinho", icon: "🎸" },
    { label: "Ukulele", icon: "🎸" },
    { label: "Flauta", icon: "🎶" },
    { label: "Oboé", icon: "🎶" },
    { label: "Clarinete", icon: "🎶" },
    { label: "Piccolo", icon: "🎶" },
    { label: "Saxofone", icon: "🎷" },
    { label: "Trompete", icon: "🎺" },
    { label: "Trompa", icon: "🎺" },
    { label: "Trombone", icon: "🎺" },
    { label: "Corneta", icon: "🎺" },
    { label: "Bateria", icon: "🥁" },
    { label: "Tambor", icon: "🥁" },
    { label: "Caixa", icon: "🥁" },
    { label: "Pandeiro", icon: "🥁" },
    { label: "Bongôs", icon: "🥁" },
    { label: "Congas", icon: "🥁" },
    { label: "Maracas", icon: "🎶" },
    { label: "Triângulo", icon: "🔔" },
    { label: "Xilofone", icon: "🎹" },
    { label: "Vibrafone", icon: "🎹" },
    { label: "Piano", icon: "🎹" },
    { label: "Órgão", icon: "🎹" },
    { label: "Acordeão", icon: "🎹" },
    { label: "Teclado eletrônico", icon: "🎹" },
    { label: "Guitarra elétrica", icon: "🎸" },
    { label: "Baixo elétrico", icon: "🎸" },
    { label: "Drum machine", icon: "🎶" },
  ];

const toggleDropdown = () => setIsOpen(!isOpen);

  const handleSelect = (option) => {
    setSelected(option);
    setIsOpen(false);
    setUserData((prev) => ({ ...prev, skill: option }));
  };

  const handleSubmit = () => {
    if (!selected) {
      setToast({ message: "Selecione uma skill antes de continuar.", type: "warning", show: true });
      return;
    }

    registerUser({ ...userData, skill: selected }, navigate, setError, setShowError);
  };

  return (
    <div className="page-container">
      <Banner welcomeText="Bem vindos ao" />
      <div className="right-container">
        <div className="form-container skills-container">
          <h2 className="skills-title">Skills</h2>

          {toast.show && (
          <ToastAlert
            message={toast.message}
            type={toast.type}
            onClose={() => setToast({ ...toast, show: false })}
          />
        )}

          <div className="dropdown-wrapper">
            <div className="dropdown-header" onClick={toggleDropdown}>
              {selected ? selected.label : "Instrumento"}
              <span className="dropdown-arrow">▾</span>
            </div>
            {isOpen && (
              <div className="dropdown-list">
                {options.map((option, index) => (
                  <div
                    key={index}
                    className="dropdown-item"
                    onClick={() => handleSelect(option)}
                  >
                    <span>{option.label}</span>
                    {option.icon && <span className="emoji-icon">{option.icon}</span>}
                  </div>
                ))}
              </div>
            )}
          </div>

          <div className="register-section">
            <div className="btn-skill">
              <ButtonForm btnName="Voltar" onClick={() => navigate("/registermotivation")} />
            </div>
            <div className="btn-skill">
              <ButtonForm btnName="Concluir" onClick={handleSubmit} />
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default RegisterSkills;