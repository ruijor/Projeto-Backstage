import React from 'react';
import { useNavigate } from 'react-router-dom';
import '../styles/EventCard.css';

const EventoCard = ({ banner, name, type, startDate, endDate, id }) => {

  const navigate = useNavigate();

  // Formatar datas para DD-MM-AAAA
  const formatDate = (isoDate) => {
    const date = new Date(isoDate);
    const day = String(date.getDate()).padStart(2, "0");
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const year = date.getFullYear();
    return `${day}-${month}-${year}`;
  };

  const handleClick = () => {
    navigate(`/event/${id}`);
  };

  return (
    <div className="evento-card">
      <img 
        src={banner || require('../assets/noimage.jpeg')} 
        alt="Evento" 
        className="evento-imagem" 
      />
      <div className="evento-info">
        <h2>{name}</h2>
        <h3>{type}</h3>
        <div className="evento-datas">
          <p>Início: {formatDate(startDate)}</p>
          <p>Fim: {formatDate(endDate)}</p>
        </div>
        <button className="evento-botao" onClick={handleClick}>Ver Mais</button>
      </div>
    </div>
  );
};

export default EventoCard;
