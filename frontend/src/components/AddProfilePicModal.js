import React, { useState } from "react";
import { Modal, Button } from "@mui/material";
import PropTypes from "prop-types";
import "../styles/AddMediaModal.css";

const AddProfilePicModal = ({ isOpen, onClose, onAddProfilePic }) => {
  const [selectedFile, setSelectedFile] = useState(null);

  const handleFileChange = (e) => {
    setSelectedFile(e.target.files[0]);
  };

  const handleAddProfilePic = () => {
    if (selectedFile) {
      onAddProfilePic(selectedFile);
      setSelectedFile(null);
    }
  };

  return (
    <Modal open={isOpen} onClose={onClose}>
      <div className="modal-container">
        <h2>Nova fotografia</h2>
        <input
          type="file"
          accept=".png, .jpg,"
          onChange={handleFileChange}
        />

        <Button className="add-button" onClick={handleAddProfilePic}>Adicionar</Button>

      </div>
    </Modal>
    
  );
};

AddProfilePicModal.propTypes = {
  isOpen: PropTypes.bool.isRequired,
  onClose: PropTypes.func.isRequired,
  onAddProfilePic: PropTypes.func.isRequired,
};

export default AddProfilePicModal;