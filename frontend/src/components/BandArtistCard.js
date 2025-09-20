import React from 'react';
import { useNavigate } from 'react-router-dom';
import '../styles/BandArtistCard.css';
import nophoto from '../assets/pessoa.png';

const BandArtistCard = ({ url, h2, h3, p, id, entity }) => {
  const navigate = useNavigate();

  const handleClick = () => {
    if (entity === 'artista') {
      navigate(`/profile/${id}`);
    } else if (entity === 'banda') {
      navigate(`/bandprofile/${id}`);
    }
  };

  const imageSrc = url ? url : nophoto;

  return (
    <div className="bandartist-card" onClick={handleClick}>
      <img 
        src={imageSrc}
        className="bandartist-image" 
        alt={`Foto de ${h2}`}
      />
      <div className="bandartist-info">
        <h2>{h2}</h2>
        <h3>{entity === 'artista' ? `${h3} Anos` : h3}</h3>
        <p>{p}</p>
      </div>
    </div>
  );
};

export default BandArtistCard;
