import React from "react";
import { useNavigate } from "react-router-dom";
import "../styles/InitialPage.css";

// Import images
import band1 from "../assets/band1.jpg";
import musicEvent from "../assets/music_event.gif";
import rehearsal from "../assets/rehearsal.gif";
import concert from "../assets/concert.gif";
import keyboard from "../assets/keyboard.jpg";
import club from "../assets/club.gif";
import studio1 from "../assets/studio1.gif";
import studio2 from "../assets/studio2.jpg";
import studio3 from "../assets/studio3.jpg";

// Import icons from Lucide
import { Music, Music2, Music3, Music4 } from "lucide-react";

const InitialPage = () => {
  const navigate = useNavigate();

  const images = [band1, musicEvent, rehearsal, concert, keyboard, club, studio1, studio2, studio3];
  const icons = [Music, Music2, Music3, Music4]; // Array com os ícones

  // Posições fixas dos ícones na área da wave e music-lines
  const fixedPositionsWaveAndLines = [
    // Posições para a wave
    { x: 1, y: 1, size: 40 },
    { x: 1, y: 10, size: 40 },
    { x: 10, y: 2, size: 30 },
    { x: 20, y: 1, size: 25 },
    { x: 5, y: 5, size: 50 },
    { x: 10, y: 10, size: 30 },
    { x: 15, y: 5, size: 45 },
    { x: 20, y: 10, size: 35 },
    { x: 24, y: 3, size: 20 },
    { x: 25, y: 5, size: 50 },
    { x: 30, y: 10, size: 35 },
    { x: 30, y: 2, size: 20 },
    { x: 35, y: 5, size: 50 },
    { x: 33, y: 2, size: 30 },
    { x: 40, y: 3, size: 30 },
    { x: 40, y: 10, size: 30 },
    { x: 45, y: 2, size: 40 },
    { x: 48, y: 5, size: 30 },
    { x: 50, y: 8, size: 25 },
    { x: 55, y: 3, size: 50 },
    { x: 60, y: 1, size: 35 },
    { x: 60, y: 10, size: 30 },
    { x: 65, y: 4, size: 45 },
    { x: 68, y: 7, size: 20 },
    { x: 70, y: 2, size: 40 },
    { x: 75, y: 6, size: 35 },
    { x: 80, y: 2, size: 25 },
    { x: 82, y: 8, size: 50 },
    { x: 85, y: 4, size: 30 },
    { x: 88, y: 1, size: 45 },
    { x: 90, y: 9, size: 35 },
    { x: 92, y: 2, size: 30 },
    { x: 95, y: 5, size: 40 },
    { x: 98, y: 3, size: 50 },
    { x: 100, y: 6, size: 20 },

    // Posições para music-lines
    { x: 1, y: 92, size: 30 },
    { x: 4, y: 95, size: 20 },
    { x: 6, y: 91, size: 40 },
    { x: 9, y: 95, size: 15 },
    { x: 11, y: 91, size: 20 },
    { x: 11, y: 95, size: 25 },
    { x: 14, y: 91, size: 30 },
    { x: 15, y: 95, size: 25 },
    { x: 18, y: 92, size: 30 },
    { x: 20, y: 96, size: 20 },
    { x: 23, y: 90, size: 35 },
    { x: 25, y: 93, size: 15 },
    { x: 28, y: 94, size: 25 },
    { x: 30, y: 90, size: 30 },
    { x: 32, y: 97, size: 20 },
    { x: 35, y: 92, size: 40 },
    { x: 37, y: 94, size: 20 },
    { x: 40, y: 96, size: 25 },
    { x: 42, y: 91, size: 30 },
    { x: 45, y: 95, size: 35 },
    { x: 47, y: 92, size: 20 },
    { x: 50, y: 96, size: 40 },
    { x: 53, y: 93, size: 25 },
    { x: 55, y: 91, size: 35 },
    { x: 58, y: 95, size: 20 },
    { x: 60, y: 94, size: 30 },
    { x: 62, y: 92, size: 40 },
    { x: 65, y: 97, size: 20 },
    { x: 67, y: 90, size: 25 },
    { x: 70, y: 94, size: 30 },
    { x: 73, y: 95, size: 20 },
    { x: 75, y: 92, size: 40 },
    { x: 78, y: 96, size: 25 },
    { x: 80, y: 93, size: 35 },
    { x: 83, y: 91, size: 20 },
    { x: 85, y: 94, size: 30 },
    { x: 87, y: 92, size: 40 },
    { x: 90, y: 97, size: 20 },
    { x: 92, y: 95, size: 25 },
    { x: 95, y: 91, size: 30 },
    { x: 98, y: 94, size: 35 },
    { x: 100, y: 96, size: 20 },
  ];

  const musicNotes = fixedPositionsWaveAndLines.map((pos, index) => {
    const Icon = icons[index % icons.length]; // Cicla entre os ícones
    return (
      <Icon
        key={index}
        className="music-note"
        style={{
          position: "absolute",
          top: `${pos.y}%`,
          left: `${pos.x}%`,
          width: `${pos.size}px`,
          height: `${pos.size}px`,
          opacity: 0.3,
          color: "#fff",
        }}
      />
    );
  });

  return (
    <div className="initial-container">
      <div className="wave"></div>
      <div className="music-notes">{musicNotes}</div>
      <nav className="navbar">
        <button onClick={() => navigate("/login")} className="login-button">
          Entrar
        </button>
      </nav>
      <div className="content">
        <div className="left-content">
          <h1 className="title">BACK<br />STAGE</h1>
          <p className="description">
            Onde podes encontrar pessoas próximas para formar bandas, criar músicas, 
            fazer amizades e participar de eventos incríveis ou até mesmo criá-los.
          </p>
        </div>
        <div className="right-content">
          {images.map((img, index) => (
            <img key={index} src={img} alt="Music Scene" className="grid-image" />
          ))}
        </div>
      </div>
      <div className="music-lines"></div>
    </div>
  );
};

export default InitialPage;