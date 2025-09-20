import React, { useEffect, useState } from "react";
import api from "../utils/api";
import "../styles/ServiceCard.css";
import noimage from "../assets/noimage.jpeg";
import { BadgeEuro } from "lucide-react";

const ServiceCard = ({ service }) => {
  const [imageUrl, setImageUrl] = useState(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchServiceImage = async () => {
      try {
        const token = localStorage.getItem("authToken");

        const listResponse = await api.get("/Media/list", {
          params: {
            entityId: service.id,
            entityType: "service",
          },
        });

        const mediaList = listResponse.data;

        if (mediaList && mediaList.length > 0) {
          const mediaId = mediaList[0].id;

          const urlResponse = await api.get("/Media/url", {
            params: { id: mediaId },
          });

          if (urlResponse.data?.url) {
            setImageUrl(urlResponse.data.url);
          }
        }
      } catch (err) {
        console.error("Erro ao buscar imagem do serviço:", err);
      } finally {
        setIsLoading(false);
      }
    };

    fetchServiceImage();
  }, [service.id]);

  return (
    <div className="service-card">
      <div className="service-image-container">
        {isLoading ? (
          <div className="service-image-loading">
            <div className="spinner-small"></div>
          </div>
        ) : (
          <img
            src={imageUrl || noimage}
            alt="Imagem do serviço"
            className="service-img"
            onError={(e) => {
              e.target.src = noimage;
            }}
          />
        )}
      </div>
      
      <div className="service-content">
        <p className="service-description">{service.description}</p>
        <div className="price-tag">
          <BadgeEuro className="price-icon" size={18} />
          <span className="price">{parseFloat(service.price).toFixed(2)}€</span>
        </div>
      </div>
    </div>
  );
};

export default ServiceCard;