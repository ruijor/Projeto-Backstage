import React from "react";
import "../styles/Banner.css";

const Banner = ({ welcomeText }) => {
    return (
      <div className="banner-container">
        <h2 className="banner-title">{welcomeText}</h2>
        <h1 className="banner-heading back">BACK</h1>
        <h1 className="banner-heading stage">STAGE</h1>
        <p className="banner-text">
          Junta-te a pessoas incríveis perto de ti e faz com que o mundo te ouça
        </p>
      </div>
    );
  };

export default Banner;