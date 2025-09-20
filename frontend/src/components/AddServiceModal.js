import React, { useState } from 'react';
import { Modal } from "@mui/material";
import PropTypes from "prop-types";
import { Upload } from "lucide-react";
import ToastAlert from "./ToastAlert";
import '../styles/AddServiceModal.css';

const AddServiceModal = ({ isOpen, onClose, onAddService }) => {
    const [formData, setFormData] = useState({
        price: '',
        description: '',
        image: null,
    });
    const [imagePreview, setImagePreview] = useState(null);
    const [toast, setToast] = useState(null);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleFileChange = (e) => {
        const file = e.target.files[0];
        if (file) {
            setFormData(prev => ({ ...prev, image: file }));
            
            // Criar prévia da imagem
            const reader = new FileReader();
            reader.onloadend = () => {
                setImagePreview(reader.result);
            };
            reader.readAsDataURL(file);
        } else {
            setFormData(prev => ({ ...prev, image: null }));
            setImagePreview(null);
        }
    };

    const resetForm = () => {
        setFormData({
            price: '',
            description: '',
            image: null,
        });
        setImagePreview(null);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        
        if (!formData.price || !formData.description) {
            setToast({ message: "Por favor preencha todos os campos obrigatórios.", type: "warning" });
            return;
        }

        try {
            await onAddService(formData);
            setToast({ message: "Serviço criado com sucesso!", type: "success" });
            resetForm();
            // Fechar modal após um pequeno delay para mostrar o toast
            setTimeout(() => {
                onClose();
                setToast(null);
            }, 1500);
        } catch (error) {
            console.error("Erro ao criar serviço:", error);
            setToast({ message: "Erro ao criar serviço. Tente novamente.", type: "error" });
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
                <div className="modal-container service-modal">
                    <h2>Criar Serviço</h2>
                    <form className="service-form" onSubmit={handleSubmit}>
                        <div className="form-group">
                            <label>Descrição do Serviço</label>
                            <textarea 
                                name="description" 
                                placeholder="Descreva o seu serviço..." 
                                value={formData.description}
                                onChange={handleChange}
                                rows={4}
                                required
                            />
                        </div>

                        <div className="form-group">
                            <label>Preço (€)</label>
                            <input
                                type="number"
                                name="price"
                                placeholder="0.00"
                                value={formData.price}
                                onChange={handleChange}
                                min="0"
                                step="0.01"
                                required
                            />
                        </div>

                        <div className="form-group image-upload">
                            <label>Imagem do Serviço</label>
                            <div className="image-upload-container">
                                <input 
                                    type="file" 
                                    id="service-image-input" 
                                    className="file-input"
                                    accept="image/*" 
                                    onChange={handleFileChange} 
                                />
                                <label htmlFor="service-image-input" className="file-upload-label">
                                    <Upload size={24} />
                                    <span>Escolher imagem</span>
                                </label>
                            </div>
                            
                            {imagePreview && (
                                <div className="image-preview">
                                    <img src={imagePreview} alt="Prévia" />
                                </div>
                            )}
                        </div>
                        <div className="modal-actions">
                            <button type="submit" className="add-skill-button">
                                Criar Serviço
                            </button>
                        </div>
                    </form>
                </div>
            </Modal>
        </>
    );
};

AddServiceModal.propTypes = {
    isOpen: PropTypes.bool.isRequired,
    onClose: PropTypes.func.isRequired,
    onAddService: PropTypes.func.isRequired,
};

export default AddServiceModal;