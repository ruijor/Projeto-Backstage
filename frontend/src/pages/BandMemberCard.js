import React from "react";
import "../styles/BandProfile.css";

function BandMemberCard({ name, surname, age, profilePicUrl, isFounder, isVacancy, onClick, icon }) {
  return (
    <div className={`band-profile-member-pill ${isFounder ? "owner" : ""} ${isVacancy ? "band-profile-vacancy-pill" : ""}`} onClick={onClick}>
      <div className="band-profile-member-avatar">
        <img
          src={profilePicUrl || "/default-avatar.png"}
          alt={`${name} ${surname}`}
        />
      </div>
      <div className="band-profile-member-info">
        <strong>{name} {surname}</strong> · {age} Anos
      </div>
      <div className="band-profile-member-icon">
        {icon}
      </div>
    </div>
  );
}



export default BandMemberCard;