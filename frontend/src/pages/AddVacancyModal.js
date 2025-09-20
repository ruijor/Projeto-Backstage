import React, { useState } from 'react';
import "../styles/AddVacancyModal.css";

function AddVacancyModal({ isOpen, onClose, onSubmit }) {
  const [form, setForm] = useState({
    category: '',
    instrument: '',
    genre: '',
    experience: ''
  });

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = () => {
    if (!form.category || !form.instrument || !form.genre || !form.experience) {
      alert("Preenche todos os campos");
      return;
    }

    onSubmit(form);
    onClose();
  };

  if (!isOpen) return null;

  return (
    <div className="vacancy-modal-overlay">
      <div className="vacancy-modal">
        <h3>Criar Nova Vaga</h3>

        <div className="vacancy-form">
          <div className="form-group">
            <label>Categoria</label>
            <input name="category" placeholder="Categoria" onChange={handleChange} />
          </div>

          <div className="form-group">
            <label>Instrumento</label>
            <input name="instrument" placeholder="Instrumento" onChange={handleChange} />
          </div>

          <div className="form-group">
            <label>Género</label>
            <input name="genre" placeholder="Género" onChange={handleChange} />
          </div>

          <div className="form-group">
            <label>Anos de experiência</label>
            <input
              name="experience"
              type="number"
              placeholder="Anos de experiência"
              onChange={handleChange}
            />
          </div>
        </div>

        <div className="modal-actions">
          <button onClick={handleSubmit} className="create-vacancy-button">Criar</button>
          <button onClick={onClose} className="cancel-button">Cancelar</button>
        </div>
      </div>
    </div>
  );
}

export default AddVacancyModal;
