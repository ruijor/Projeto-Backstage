import React from 'react';
import { useNavigate } from 'react-router-dom';
import '../styles/StudioCard.css';
import noimage from '../assets/noimage.jpeg'
import { Star } from 'lucide-react';

const StudioCard = ({ 
  entityType, 
  entityId, 
  rating = 0, 
  num_rating = 0, 
  type = "", 
  price = 0, 
  description = "", 
  imageUrl 
}) => {
  const navigate = useNavigate();

  const handleRedirect = () => {
    if (entityType === "studio") {
      navigate(`/studio/${entityId}`);
    } else if (entityType === "services") {
      navigate(`/service/${entityId}`);
    }
  };

  const renderStars = () => {
    const stars = [];
    const fullStars = Math.floor(rating);
    const decimal = rating - fullStars;

    for (let i = 1; i <= 5; i++) {
      if (i <= fullStars) {
        stars.push(
          <Star 
            key={i}
            size={24}
            color="#E43D12"
            fill="#E43D12"
          />
        );
      } else if (i === fullStars + 1 && decimal > 0) {
        stars.push(
          <div key={i} style={{ position: 'relative', width: '24px', height: '24px' }}>
            <Star
              size={24}
              color="#D0D0D0"
              fill="#D0D0D0"
            />
            <div
              style={{
                position: 'absolute',
                top: 0,
                left: 0,
                width: `${decimal * 100}%`,
                height: '100%',
                overflow: 'hidden',
              }}
            >
              <Star
                size={24}
                color="#E43D12"
                fill="#E43D12"
              />
            </div>
          </div>
        );
      } else {
        stars.push(
          <Star 
            key={i}
            size={24}
            color="#D0D0D0"
            fill="#D0D0D0"
          />
        );
      }
    }

    return stars;
  };

  return (
    <div className="studio-card">
      <img 
        src={imageUrl || noimage}
        alt="studio" 
        className="studio-imagem" 
      />
      <div className="studio-info">
        <div className="studio-header">
          <h2 className="studio-titulo">
            {entityType === "studio" ? `Estúdio de ${type}` : "Serviço"}
          </h2>
          <span className="studio-preco">{price}€ por hora</span>
        </div>
        {entityType === "services" && (
          <p>{description}</p>
        )}
        <div className="studio-rating">
          {renderStars()}
          <p>({num_rating} Reviews)</p>
        </div>
        <button className="studio-botao" onClick={handleRedirect}>Ver Mais</button>
      </div>
    </div>
  );
};

export default StudioCard;
