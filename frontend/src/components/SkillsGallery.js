import React, { useState } from "react";
import Modal from "@mui/material/Modal";
import { GetSkillQualification, GetSkillCertificate } from "../utils/services";
import "../styles/SkillsGallery.css";

const instrumentIcons = {
  "Violino": "🎻",
  "Guitarra": "🎸",
  "Guitarra de Jazz": "🎸",
  "Guitarra Acústica": "🎸",
  "Violão": "🎸",
  "Ukulele": "🪕",
  "Cavaquinho": "🪕",
  "Piano": "🎹",
  "Teclado": "🎹",
  "Bateria": "🥁",
  "Percussão": "🥁",
  "Baixo": "🎸",
  "Flauta": "🎼",
  "Saxofone": "🎷",
  "Trompete": "🎺",
  "Corneta": "📯",
  "Bombardino": "🎺",
  "Acordeão": "🪗",
  "Voz": "🎤",
  "Fotografia": "📷",
  "Videografia": "🎥",
  "Gestão": "📊",
  "Engenharia de som": "🎚️"
};

const genreIcons = {
  "Clássico": "🎻",
  "Jazz": "🎷",
  "Pop": "🎵",
  "Rock": "🤘",
  "Blues": "🎶",
  "Ambiente": "🌌",
  "Metal": "🤘",
  "Eletrônica": "🎧",
  "Hip Hop": "🎤",
  "Folk": "🪕",
  "Funk": "🎶",
  "Reggae": "🟢",
  "Sertanejo": "🎼",
  "Rap": "🎤",
  "R&B": "💿",
  "Soul": "🎙️",
  "Gospel": "🙏",
  "K-Pop": "🍙"
};

function SkillsGallery({ skills }) {
  const [selectedSkill, setSelectedSkill] = useState(null);
  const [qualification, setQualification] = useState(null);
  const [certificateUrl, setCertificateUrl] = useState(null);
  const [loading, setLoading] = useState(false);

  const handleSkillSelect = async (skill) => {
    setSelectedSkill(skill);
    setLoading(true);
    setQualification(null);
    setCertificateUrl(null);
    
    if (skill) {
      const token = localStorage.getItem("authToken");
      
      try {
        // Buscar qualificação
        const qualificationData = await GetSkillQualification(skill.id, token);
        setQualification(qualificationData);
        
        // Buscar certificado
        const certUrl = await GetSkillCertificate(skill.id, token);
        setCertificateUrl(certUrl);
      } catch (error) {
        console.error("Erro ao buscar dados adicionais da skill:", error);
      }
    }
    
    setLoading(false);
  };

  const getLabel = (category) => {
    switch (category) {
      case "Música": return "Instrumento musical";
      case "Fotografia": return "Tipo de Câmera";
      case "Videografia": return "Equipamento";
      case "Gestão": return "Área de Gestão";
      case "Engenharia de som": return "DAW Preferida";
      default: return "Categoria";
    }
  };

  const getGenreLabel = (category) => {
    switch (category) {
      case "Música": return "Estilo musical";
      case "Fotografia": return "Especialização";
      case "Videografia": return "Estilo de Vídeo";
      case "Gestão": return "Ferramentas Usadas";
      case "Engenharia de som": return "Tipo de Som";
      default: return "Detalhes";
    }
  };

  return (
    <div className="skills-gallery">
      {skills.map((skill, index) => (
        <div className="skill-card" key={index} onClick={() => handleSkillSelect(skill)}>
          <div className="skill-header">
            <div className="skill-icon">
              {instrumentIcons[skill.instrument] || instrumentIcons[skill.category] || "🎵"}
            </div>
            <h3 className="skill-category">{skill.category}</h3>
          </div>

          <p><strong>{getLabel(skill.category)}:</strong> {skill.instrument || "Não especificado"}</p>
          <p className="skill-experience">
            {skill.experience === 0 ? 
              <><strong>Sem Experiência</strong></> : 
              <><strong>Experiência de</strong> {skill.experience} {skill.experience === 1 ? "ano" : "anos"}</>
            }
          </p>
          <p><strong>{getGenreLabel(skill.category)}:</strong> {skill.genre || "Não especificado"} {genreIcons[skill.genre] || ""}</p>
        </div>
      ))}

      <Modal open={!!selectedSkill} onClose={() => setSelectedSkill(null)}>
        <div className="modal-container skill-modal">
          {selectedSkill && (
            <>
              <div className="skill-header">
                <div className="skill-icon">
                  {instrumentIcons[selectedSkill.instrument] || instrumentIcons[selectedSkill.category] || "🎵"}
                </div>
                <h3 className="skill-category">{selectedSkill.category}</h3>
              </div>

              <p><strong>{getLabel(selectedSkill.category)}:</strong> {selectedSkill.instrument || "Não especificado"}</p>
              <p>
                {selectedSkill.experience === 0 ? 
                  <><strong>Sem Experiência</strong></> : 
                  <><strong>Experiência de </strong> {selectedSkill.experience} {selectedSkill.experience === 1 ? "ano" : "anos"}</>
                }
              </p>
              <p><strong>{getGenreLabel(selectedSkill.category)}:</strong> {selectedSkill.genre || "Não especificado"} {genreIcons[selectedSkill.genre] || ""}</p>

              {loading && <p>A carregar informações adicionais...</p>}

              {qualification && (
                <p><strong>Empresa:</strong> {qualification}</p>
              )}

              {certificateUrl && (
                <div className="certificado-preview">
                  <strong>Certificado</strong>
                  <img
                    src={certificateUrl}
                    alt="Certificado"
                    className="certificado-img"
                  />
                </div>
              )}
            </>
          )}
        </div>
      </Modal>
    </div>
  );
}

export default SkillsGallery;