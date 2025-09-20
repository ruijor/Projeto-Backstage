import React, { useState } from "react";
import { Modal } from "@mui/material";
import PropTypes from "prop-types";
import { Upload, Camera, MapPin, Calendar, Users } from "lucide-react";
import ToastAlert from "./ToastAlert";
import "../styles/AddEventModal.css";

function AddEventModal({ isOpen, onClose, onAddEvent }) {
  const [eventName, setEventName] = useState("");
  const [description, setDescription] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [bandLimit, setBandLimit] = useState("");
  const [eventImage, setEventImage] = useState(null);
  const [eventImagePreview, setEventImagePreview] = useState(null);
  const [toast, setToast] = useState(null);

  const eventTypes = [
    "Concerto",
    "Festival",
    "Showcase",
    "Open Mic",
    "Competição",
    "Jam Session",
    "Workshop Musical",
    "Gravação Live"
  ];

  const [eventType, setEventType] = useState("");

  const handleSubmit = (e) => {
    e.preventDefault();

    if (!eventName.trim()) {
      setToast({ type: "error", message: "Nome do evento é obrigatório!" });
      return;
    }

    if (!startDate) {
      setToast({ type: "error", message: "Data de inicio do evento é obrigatória!" });
      return;
    }

    if (!endDate) {
      setToast({ type: "error", message: "Data de fim do evento é obrigatória!" });
      return;
    }

    if (!bandLimit || bandLimit <= 0) {
      setToast({ type: "error", message: "Limite de bandas deve ser maior que 0!" });
      return;
    }

    // Validar se a data não é no passado
    const eventDateTime = new Date(`${startDate}}`);
    const now = new Date();
    if (eventDateTime <= now) {
      setToast({ type: "error", message: "A data do evento deve ser no futuro!" });
      return;
    }

    const eventData = {
      name: eventName.trim(),
      description: description.trim(),
      startDate: startDate,
      endDate: endDate,
      bandLimit: parseInt(bandLimit, 10),
      type: eventType,
      image: eventImage,
    };

    try {
        console.log("Evento a ser adicionado:", eventData);

      onAddEvent(eventData);

      setToast({ type: "success", message: "Evento criado com sucesso!" });
      resetForm();
    } catch (err) {
      console.error("Erro ao criar evento:", err);
      setToast({ type: "error", message: "Erro ao criar o evento. Por favor, tente novamente." });
    }
  };

  const resetForm = () => {
    setEventName("");
    setDescription("");
    setStartDate("");
    setEndDate("");
    setBandLimit("");
    setEventType("");
    setEventImage(null);
    setEventImagePreview(null);
  };

  const handleFileChange = (e) => {
    const file = e.target.files[0];
    if (file) {
      // Verificar se é uma imagem
      if (!file.type.startsWith('image/')) {
        setToast({ type: "error", message: "Por favor, selecione apenas arquivos de imagem." });
        return;
      }
      console.log("Arquivo selecionado:", file);
    
      console.log("Imagem do evento selecionada:", eventImage);

  
      // Criar uma prévia da imagem
      const reader = new FileReader();
      reader.onloadend = () => {
        setEventImagePreview(reader.result);
      };
      reader.readAsDataURL(file);

            setEventImage(file);
            if(eventImage) {
        console.log("Imagem do evento selecionada:", eventImage);
      } else {
        toast({ type: "error", message: "Erro ao carregar a imagem do evento." });
      }
    } else {
      setEventImage(null);
      setEventImagePreview(null);
    }
  };

  const handleClose = () => {
    resetForm();
    onClose();
  };

  // Obter data mínima (hoje)
  const today = new Date().toISOString().split('T')[0];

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
        <div className="modal-container event-modal">
          <h2>Criar Novo Evento</h2>
          <form className="event-form" onSubmit={handleSubmit}>
            
          {/* Seção de imagem do evento */}
            <div className="form-group image-upload-section">
              <label>Banner do Evento</label>
              <div className="event-image-container">
                <div className="event-image-preview">
                  {eventImagePreview ? (
                    <img src={eventImagePreview} alt="Preview do evento" />
                  ) : (
                    <div className="image-placeholder">
                      <Camera size={48} color="#ccc" />
                      <span>Adicionar Banner</span>
                    </div>
                  )}
                </div>
                <input 
                  type="file" 
                  id="event-image-input" 
                  className="file-input"
                  accept="image/*" 
                  onChange={handleFileChange} 
                />
                <label htmlFor="event-image-input" className="upload-button">
                  <Upload size={16} />
                  {eventImage ? "Alterar Banner" : "Selecionar Banner"}
                </label>
              </div>
            </div>

            {/* Nome do evento */}
            <div className="form-group">
              <label>Nome do Evento *</label>
              <input 
                type="text" 
                placeholder="Ex: Festival de Verão 2025"
                value={eventName} 
                onChange={(e) => setEventName(e.target.value)}
                maxLength={100}
                required 
              />
            </div>

            {/* Tipo do evento */}
            <div className="form-group">
              <label>Tipo de Evento</label>
              <select 
                value={eventType} 
                onChange={(e) => setEventType(e.target.value)}
              >
                <option value="">Selecione um tipo (opcional)</option>
                {eventTypes.map((type) => (
                  <option key={type} value={type}>
                    {type}
                  </option>
                ))}
              </select>
            </div>

            {/* Descrição */}
            <div className="form-group">
              <label>Descrição</label>
              <textarea 
                placeholder="Descreva o seu evento..."
                value={description} 
                onChange={(e) => setDescription(e.target.value)}
                maxLength={500}
                rows={3}
              />
              <div className="form-help">
                {description.length}/500 caracteres
              </div>
            </div>

            {/* Data e Hora */}
            <div className="form-row">
              <div className="form-group">
                <label>Data do inicio do Evento *</label>
                <div className="input-with-icon">
                  <Calendar size={20} color="#9CA3AF" />
                  <input 
                    type="date" 
                    value={startDate} 
                    onChange={(e) => setStartDate(e.target.value)}
                    min={today}
                    required 
                  />
                </div>
              </div>
              <div className="form-group">
                <label>Data de fim do Evento *</label>
                <input 
                  type="date"
                  value={endDate} 
                  onChange={(e) => setEndDate(e.target.value)}
                  required 
                />
              </div>
            </div>

            {/* Limite de bandas */}
            <div className="form-group">
              <label>Limite de Bandas *</label>
              <div className="input-with-icon">
                <Users size={20} color="#9CA3AF" />
                <input 
                  type="number" 
                  placeholder="Ex: 10"
                  value={bandLimit} 
                  onChange={(e) => setBandLimit(e.target.value)}
                  min="1"
                  max="100"
                  required 
                />
              </div>
              <div className="form-help">
                Número máximo de bandas que podem participar
              </div>
            </div>

            <div className="modal-actions">
              <button type="submit" className="create-event-button">
                Criar Evento
              </button>
            </div>
          </form>
        </div>
      </Modal>
    </>
  );
}

AddEventModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddEvent: PropTypes.func.isRequired,
};

export default AddEventModal;