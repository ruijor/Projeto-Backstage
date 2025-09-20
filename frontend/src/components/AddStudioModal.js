import React, { useState } from "react";
import { Modal } from "@mui/material";
import PropTypes from "prop-types";
import { Upload, Camera } from "lucide-react";
import ToastAlert from "./ToastAlert";
import "../styles/AddStudioModal.css";

function AddStudioModal({ isOpen, onClose, onAddStudio }) {
  const [tipo, setTipo] = useState("");
  const [precoCoverage, setPrecoCoverage] = useState("");
  const [postalCode, setPostalCode] = useState("");
  const [studioImage, setStudioImage] = useState(null);
  const [studioImagePreview, setStudioImagePreview] = useState(null);
  const [toast, setToast] = useState(null);

  const studioTypes = [
    "Gravação",
    "Ensaio",
    "Mixagem",
    "Masterização",
    "Produção Musical",
    "Podcast"
  ];

  const handleSubmit = (e) => {
    e.preventDefault();

    if (!tipo.trim()) {
      setToast({ type: "error", message: "Tipo de estúdio é obrigatório!" });
      return;
    }

    if (!precoCoverage || precoCoverage <= 0) {
      setToast({ type: "error", message: "Preço por hora é obrigatório e deve ser maior que 0!" });
      return;
    }

    const studioData = {
      tipo: tipo.trim(),
      precoCoverage: parseFloat(precoCoverage),
      banner: studioImage,
    };

    try {
      onAddStudio(studioData);
      setToast({ type: "success", message: "Estúdio criado com sucesso!" });
      resetForm();
    } catch (err) {
      console.error("Erro ao criar estúdio:", err);
      setToast({ type: "error", message: "Erro ao criar o estúdio. Por favor, tente novamente." });
    }
  };

  const resetForm = () => {
    setTipo("");
    setPrecoCoverage("");
    setStudioImage(null);
    setStudioImagePreview(null);
  };


  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      // Verificar se é uma imagem
      if (!file.type.startsWith('image/')) {
        setToast({ type: "error", message: "Por favor, selecione apenas arquivos de imagem." });
        return;
      }
      
      setStudioImage(file);
      
      // Criar uma prévia da imagem
      const reader = new FileReader();
      reader.onloadend = () => {
        setStudioImagePreview(reader.result);
      };
      reader.readAsDataURL(file);
    } else {
      setStudioImage(null);
      setStudioImagePreview(null);
    }
  };

  const handleClose = () => {
    resetForm();
    onClose();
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
      <Modal open={isOpen} onClose={handleClose}>
        <div className="modal-container studio-modal">
          <h2>Criar Novo Estúdio</h2>
          <form className="studio-form" onSubmit={handleSubmit}>
            
            {/* Seção de imagem do estúdio */}
            <div className="form-group image-upload-section">
              <label>Banner do Estúdio</label>
              <div className="studio-image-container">
                <div className="studio-image-preview">
                  {studioImagePreview ? (
                    <img src={studioImagePreview} alt="Preview do estúdio" />
                  ) : (
                    <div className="image-placeholder">
                      <Camera size={48} color="#ccc" />
                      <span>Adicionar Banner</span>
                    </div>
                  )}
                </div>
                <input 
                  type="file" 
                  id="studio-image-input" 
                  className="file-input"
                  accept="image/*" 
                  onChange={handleFileChange} 
                />
                <label htmlFor="studio-image-input" className="upload-button">
                  <Upload size={16} />
                  {studioImage ? "Alterar Banner" : "Selecionar Banner"}
                </label>
              </div>
            </div>

            {/* Tipo do estúdio */}
            <div className="form-group">
              <label>Tipo de Estúdio *</label>
              <select 
                value={tipo} 
                onChange={(e) => setTipo(e.target.value)} 
                required
              >
                <option value="">Selecione um tipo</option>
                {studioTypes.map((type) => (
                  <option key={type} value={type}>
                    {type}
                  </option>
                ))}
              </select>
            </div>

            {/* Preço por hora */}
            <div className="form-group">
              <label>Preço por Hora (€) *</label>
              <input 
                type="number" 
                placeholder="Ex: 25.00"
                value={precoCoverage} 
                onChange={(e) => setPrecoCoverage(e.target.value)}
                min="0"
                step="0.01"
                required 
              />
            </div>

            <div className="modal-actions">
              <button type="submit" className="create-studio-button">
                Criar Estúdio
              </button>
            </div>
          </form>
        </div>
      </Modal>
    </>
  );
}

AddStudioModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddStudio: PropTypes.func.isRequired,
};

export default AddStudioModal;