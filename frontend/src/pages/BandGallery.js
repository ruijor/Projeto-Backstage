import React from "react";
import "../styles/BandProfile.css";

function BandGallery({ images = [], bandName }) {
  if (images.length === 0) return null;

  return (
    <div className="band-profile-gallery-wrapper">
      <h3 className="band-profile-gallery-title">
        Vídeos e fotos dos <strong>{bandName}</strong>
      </h3>
      <div className="band-profile-gallery-grid">
        {images.map((obj, index) => (
          <div key={index} className="band-profile-gallery-card">
            <img src={obj.url} alt={`Galeria ${index + 1}`} />
          </div>
        ))}
      </div>
    </div>
  );
}

export default BandGallery;