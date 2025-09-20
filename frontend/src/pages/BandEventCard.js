import React from "react";
import "../styles/BandProfile.css";

function BandEventCard({ title, description }) {
  return (
    <div className="band-profile-event-card">
      <img src="/event-placeholder.jpg" alt="Evento" className="band-profile-event-image" />
      <h4 className="band-profile-event-title">{title}</h4>
      <p className="band-profile-event-description">{description}</p>
      <button className="band-profile-event-button">Ver mais</button>
    </div>
  );
}

export default BandEventCard;