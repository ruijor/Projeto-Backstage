import React, { useState } from "react";
import { Modal, Button } from "@mui/material";
import PropTypes from "prop-types";
import "../styles/AddMediaModal.css";

const AddMediaModal = ({ isOpen, onClose, onAddMedia }) => {
  const [selectedFile, setSelectedFile] = useState(null);

  const handleFileChange = (e) => {
    setSelectedFile(e.target.files[0]);
  };

  const handleAddMedia = () => {
    if (selectedFile) {
      onAddMedia(selectedFile);
      setSelectedFile(null);
    }
  };

  return (
    <Modal open={isOpen} onClose={onClose}>
      <div className="modal-container">
        <h2>Adicionar Mídia</h2>
        <input
          type="file"
          accept=".png, .jpg, .mp4"
          onChange={handleFileChange}
        />

        <Button className="add-button" onClick={handleAddMedia}>Adicionar</Button>

      </div>
    </Modal>
    
  );
};

AddMediaModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddMedia: PropTypes.func.isRequired,
};

export default AddMediaModal;