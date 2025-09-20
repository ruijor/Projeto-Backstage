import React, { useState } from "react";
import { Modal } from "@mui/material";
import PropTypes from "prop-types";
import { Upload } from "lucide-react";
import ToastAlert from "./ToastAlert";
import "../styles/AddSkillModal.css";

function AddSkillModal({ isOpen, onClose, onAddSkill }) {
  const [imagePreview, setImagePreview] = useState(null);
  const [tipo, setTipo] = useState("Música");
  const [experiencia, setExperiencia] = useState("");
  const [qualificacoes, setQualificacoes] = useState("");
  const [certificado, setCertificado] = useState(null);
  const [certificadoPreview, setCertificadoPreview] = useState(null);
  const [campo1, setCampo1] = useState("");
  const [campo2, setCampo2] = useState("");
  const [toast, setToast] = useState(null);

  const tipos = ["Música", "Fotografia", "Videografia", "Gestão", "Engenharia de som"];

  const instruments = [
    "Violino", "Guitarra", "Guitarra de Jazz", "Guitarra Acústica", "Piano",
    "Bateria", "Baixo", "Flauta", "Saxofone", "Trompete", "Voz",
    "Teclado", "Ukulele", "Acordeão", "Percussão", "Violão", "Cavaquinho",
    "Trompete Piccolo", "Corneta", "Bombardino", "Saxofone Soprano",
  ];

  const genres = [
    "Clássico", "Jazz", "Pop", "Rock", "Blues", "Ambiente",
    "Metal", "Eletrônica", "Hip Hop", "Folk", "Funk", "Reggae",
    "Sertanejo", "Rap", "R&B", "Soul", "Gospel", "K-Pop"
  ];

  const handleSubmit = (e) => {
    e.preventDefault();

    const skillData = {
      tipo,
      experiencia,
      qualificacoes,
      certificado,
      instrumento: campo1,
      genero: campo2,
    };

    try {
      onAddSkill(skillData);
      setToast({ type: "success", message: "Skill adicionada com sucesso!" });
      resetForm();
    } catch (err) {
      console.error("Erro ao adicionar skill:", err);
      setToast({ type: "error", message: "Erro ao adicionar a skill. Por favor, tente novamente." });
    }
  };

  const resetForm = () => {
    setExperiencia("");
    setQualificacoes("");
    setCertificado(null);
    setCertificadoPreview(null);
    setCampo1("");
    setCampo2("");
  };

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      setCertificado(file);
      
      // Criar uma prévia da imagem
      const reader = new FileReader();
      reader.onloadend = () => {
        setCertificadoPreview(reader.result);
      };
      reader.readAsDataURL(file);
    } else {
      setCertificado(null);
      setCertificadoPreview(null);
    }
  };

  const renderCamposEspecificos = () => {
    switch (tipo) {
      case "Música":
        return (
          <>
            <div className="form-group">
              <label>Instrumento</label>
              <select value={campo1} onChange={(e) => setCampo1(e.target.value)} required>
                <option value="">Selecione um instrumento</option>
                {instruments.map((i, idx) => (
                  <option key={idx} value={i}>{i}</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Género Musical</label>
              <select value={campo2} onChange={(e) => setCampo2(e.target.value)} required>
                <option value="">Selecione um género</option>
                {genres.map((g, idx) => (
                  <option key={idx} value={g}>{g}</option>
                ))}
              </select>
            </div>
          </>
        );
      case "Fotografia":
        return (
          <>
            <div className="form-group">
              <label>Tipo de Câmera</label>
              <input value={campo1} onChange={(e) => setCampo1(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Especialização</label>
              <input value={campo2} onChange={(e) => setCampo2(e.target.value)} required />
            </div>
          </>
        );
      case "Videografia":
        return (
          <>
            <div className="form-group">
              <label>Equipamento de Vídeo</label>
              <input value={campo1} onChange={(e) => setCampo1(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Estilo de Vídeo</label>
              <input value={campo2} onChange={(e) => setCampo2(e.target.value)} required />
            </div>
          </>
        );
      case "Gestão":
        return (
          <>
            <div className="form-group">
              <label>Área de Gestão</label>
              <input value={campo1} onChange={(e) => setCampo1(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Ferramentas Usadas</label>
              <input value={campo2} onChange={(e) => setCampo2(e.target.value)} />
            </div>
          </>
        );
      case "Engenharia de som":
        return (
          <>
            <div className="form-group">
              <label>DAW Preferida</label>
              <input value={campo1} onChange={(e) => setCampo1(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Tipo de Som</label>
              <input value={campo2} onChange={(e) => setCampo2(e.target.value)} required />
            </div>
          </>
        );
      default:
        return null;
    }
  };

  return (
    <>
      {toast && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast(null)}
        />
      )}
      <Modal open={isOpen} onClose={onClose}>
        <div className="modal-container skill-modal">
          <h2>Adicionar Skill - {tipo}</h2>
          <form className="skill-form" onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Tipo</label>
              <select value={tipo} onChange={(e) => setTipo(e.target.value)} required>
                {tipos.map((t, idx) => (
                  <option key={idx} value={t}>{t}</option>
                ))}
              </select>
            </div>

            {renderCamposEspecificos()}

            <div className="form-group">
              <label>Anos de experiência</label>
              <input type="number" min="0" max="70" value={experiencia} onChange={(e) => setExperiencia(e.target.value)} required />
            </div>

            <div className="form-group">
              <label>Empresa</label>
              <input 
                type="text" 
                placeholder="Ex: Deloitte Musically" 
                value={qualificacoes} 
                onChange={(e) => setQualificacoes(e.target.value)} 
              />
            </div>

            <div className="form-group image-upload">
              <label>Certificado / Imagem</label>
              <div className="image-upload-container">
                <input 
                  type="file" 
                  id="certificado-input" 
                  className="file-input"
                  accept=".jpg,.jpeg,.png"
                  onChange={handleFileChange} 
                />
                <label htmlFor="certificado-input" className="file-upload-label">
                  <Upload size={24} />
                  <span>Escolher imagem</span>
                </label>
              </div>

              {certificadoPreview && (
                <div className="image-preview">
                  <img src={certificadoPreview} alt="Prévia do certificado" />
                </div>
              )}
            </div>


            <div className="modal-actions">
              <button type="submit" className="add-skill-button">Criar</button>
            </div>
          </form>
        </div>
      </Modal>
    </>
  );
}

AddSkillModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddSkill: PropTypes.func.isRequired,
};

export default AddSkillModal;