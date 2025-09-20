import React, { useState } from "react";
import { Modal } from "@mui/material";
import PropTypes from "prop-types";
import { Upload, Camera } from "lucide-react";
import ToastAlert from "./ToastAlert";
import "../styles/AddBandModal.css";

function AddBandModal({ isOpen, onClose, onAddBand }) {
  const [nome, setNome] = useState("");
  const [descricao, setDescricao] = useState("");
  const [bandImage, setBandImage] = useState(null);
  const [bandImagePreview, setBandImagePreview] = useState(null);
  const [toast, setToast] = useState(null);

  const handleSubmit = (e) => {
    e.preventDefault();

    if (!nome.trim()) {
      setToast({ type: "error", message: "Nome da banda é obrigatório!" });
      return;
    }

    const bandData = {
      nome: nome.trim(),
      descricao: descricao.trim() || "",
      image: bandImage,
    };

    try {
      onAddBand(bandData);
      setToast({ type: "success", message: "Banda criada com sucesso!" });
      resetForm();
    } catch (err) {
      console.error("Erro ao criar banda:", err);
      setToast({ type: "error", message: "Erro ao criar a banda. Por favor, tente novamente." });
    }
  };

  const resetForm = () => {
    setNome("");
    setDescricao("");
    setBandImage(null);
    setBandImagePreview(null);
  };

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      // Verificar se é uma imagem
      if (!file.type.startsWith('image/')) {
        setToast({ type: "error", message: "Por favor, selecione apenas arquivos de imagem." });
        return;
      }
      debugger;
      setBandImage(file);
      
      // Criar uma prévia da imagem
      const reader = new FileReader();
      reader.onloadend = () => {
        setBandImagePreview(reader.result);
      };
      reader.readAsDataURL(file);
    } else {
      setBandImage(null);
      setBandImagePreview(null);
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
        <div className="modal-container band-modal">
          <h2>Criar Nova Banda</h2>
          <form className="band-form" onSubmit={handleSubmit}>
            
            {/* Seção de imagem da banda */}
            <div className="form-group image-upload-section">
              <label>Imagem da Banda</label>
              <div className="band-image-container">
                <div className="band-image-preview">
                  {bandImagePreview ? (
                    <img src={bandImagePreview} alt="Preview da banda" />
                  ) : (
                    <div className="image-placeholder">
                      <Camera size={48} color="#ccc" />
                      <span>Adicionar Imagem</span>
                    </div>
                  )}
                </div>
                <input 
                  type="file" 
                  id="band-image-input" 
                  className="file-input"
                  accept="image/*" 
                  onChange={handleFileChange} 
                />
                <label htmlFor="band-image-input" className="upload-button">
                  <Upload size={16} />
                  {bandImage ? "Alterar Imagem" : "Selecionar Imagem"}
                </label>
              </div>
            </div>

            {/* Nome da banda */}
            <div className="form-group">
              <label>Nome da Banda *</label>
              <input 
                type="text" 
                placeholder="Digite o nome da banda"
                value={nome} 
                onChange={(e) => setNome(e.target.value)} 
                required 
              />
            </div>

            {/* Descrição */}
            <div className="form-group">
              <label>Descrição</label>
              <textarea 
                placeholder="Digite uma descrição para a banda"
                value={descricao} 
                onChange={(e) => setDescricao(e.target.value)}
                rows={4}
              />
            </div>

            <div className="modal-actions">
              <button type="submit" className="create-band-button">
                Criar Banda
              </button>
            </div>
          </form>
        </div>
      </Modal>
    </>
  );
}

AddBandModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddBand: PropTypes.func.isRequired,
};

export default AddBandModal;