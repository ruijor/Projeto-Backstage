import React, { useEffect, useState } from "react";
import Modal from "@mui/material/Modal";
import { useNavigate } from "react-router-dom";
import { MapPin } from "lucide-react";
import defaultEventImg from "../assets/homeWallpaper.png";
import {
  GetUserEventParticipations,
  GetAllEvents,
  GetAllLocations,
  GetSpecificUserInfo,
  GetEventBanner,
  GetSpecificBandInfo,
} from "../utils/services";

function BandEvents({ bandId }) {
  const navigate = useNavigate();
  const [participatedEvents, setParticipatedEvents] = useState([]);
  const [selectedEvent, setSelectedEvent] = useState(null);
  const [locations, setLocations] = useState([]);
  const [userNameMap, setUserNameMap] = useState({});
  const [participationData, setParticipationData] = useState([]);
  const [eventImages, setEventImages] = useState({});

  useEffect(() => {
    const fetchData = async () => {
      const token = localStorage.getItem("authToken");
      try {
        const [participations, allEvents, allLocations] = await Promise.all([
          GetUserEventParticipations(bandId, token),
          GetAllEvents(token),
          GetAllLocations(token),
        ]);

        setParticipationData(participations);

        const bandEventIds = participations
          .filter((p) => p.entityId === bandId && p.entityType === "band")
          .map((p) => p.eventId);

        const matchedEvents = allEvents.filter((ev) =>
          bandEventIds.includes(ev.id)
        );
        setParticipatedEvents(matchedEvents);
        setLocations(allLocations);

        const creatorIds = [...new Set(matchedEvents.map((ev) => ev.owner))];
        const nameMap = {};
        await Promise.all(
          creatorIds.map(async (id) => {
            const userInfo = await GetSpecificUserInfo(id, token);
            nameMap[id] = `${userInfo.name} ${userInfo.surname}`;
          })
        );
        setUserNameMap(nameMap);

        const imageMap = {};
        await Promise.all(
          matchedEvents.map(async (ev) => {
            const url = await GetEventBanner(ev.id, token);
            imageMap[ev.id] = url || defaultEventImg;
          })
        );
        setEventImages(imageMap);
      } catch (error) {
        console.error("Erro ao carregar eventos participados da banda:", error);
      }
    };

    fetchData();
  }, [bandId]);

  const getLocationDistrict = (locationId) => {
    const loc = locations.find((l) => l.id === locationId);
    return loc ? loc.district : "-";
  };

  const formatDateTime = (dateStr) => {
    const date = new Date(dateStr);
    const day = date.getDate();
    const monthName = date.toLocaleString("pt-PT", { month: "long" });
    const year = date.getFullYear();
    const hours = date.getHours();
    const minutes = date.getMinutes().toString().padStart(2, "0");
    return `${day} de ${
      monthName.charAt(0).toUpperCase() + monthName.slice(1)
    } ${year} às ${hours}h${minutes}`;
  };

  const navigateToEventPage = (eventId, e) => {
    e.stopPropagation();
    navigate(`/event/${eventId}`);
  };

  return (
    <div className="events-gallery">
      {participatedEvents.length === 0 ? (
        <p className="no-media-message">
          Esta banda não participou em eventos
        </p>
      ) : (
        participatedEvents.map((event) => (
          <div className="event-card" key={event.id}>
            <div
              className="event-card-body"
              onClick={() => setSelectedEvent(event)}
            >
              <div className="event-image-container">
                <img
                  src={eventImages[event.id] || defaultEventImg}
                  alt="Imagem do Evento"
                  className="event-image"
                  onClick={(e) => navigateToEventPage(event.id, e)}
                  style={{ cursor: "pointer" }}
                />
              </div>
              <div className="event-basic-footer">
                <small className="event-title">
                  <strong>🎤 {event.name}</strong>
                </small>
              </div>
              <p>
                <strong>Limite de bandas:</strong> {event.bandLimit}
              </p>
              <p>
                <strong>Organizador:</strong> {userNameMap[event.owner] || `ID ${event.owner}`}
              </p>
              <p className="location-row">
                <MapPin size={16} style={{ marginRight: 4 }} />
                {getLocationDistrict(event.locationId)}
              </p>
            </div>
          </div>
        ))
      )}

      <Modal open={!!selectedEvent} onClose={() => setSelectedEvent(null)}>
        <div className="modal-container event-modal">
          {selectedEvent && (
            <>
              <div
                className="event-header"
                style={{ textAlign: "center", position: "relative" }}
              >
                <div className="modal-image-thumb">
                  <img
                    src={eventImages[selectedEvent.id] || defaultEventImg}
                    alt="Banner do Evento"
                    style={{
                      width: "100px",
                      height: "70px",
                      borderRadius: "6px",
                      position: "absolute",
                      top: "0",
                      right: "0",
                      cursor: "pointer",
                    }}
                    onClick={(e) => {
                      e.stopPropagation();
                      navigateToEventPage(selectedEvent.id, e);
                      setSelectedEvent(null);
                    }}
                  />
                </div>
                <div className="event-icon bordered-icon">🎤</div>
                <h2
                  className="event-title"
                  style={{ fontSize: "26px", marginTop: "10px" }}
                >
                  {selectedEvent.name}
                </h2>
              </div>
              <div className="event-details">
                <p>
                  <strong>Tipo:</strong> {selectedEvent.type}
                </p>
                <p>
                  <strong>Limite de bandas:</strong> {selectedEvent.bandLimit}
                </p>
                <p>
                  <strong>Organizador:</strong> {userNameMap[selectedEvent.owner] || `ID ${selectedEvent.owner}`}
                </p>
                <p>
                  <strong>Data de Início:</strong> {formatDateTime(selectedEvent.startDate)}
                </p>
                <p>
                  <strong>Data de Fim:</strong> {formatDateTime(selectedEvent.endDate)}
                </p>
                <p>
                  <MapPin size={16} style={{ marginRight: 4 }} />
                  {locations.find(l => l.id === selectedEvent.locationId)?.district || "-"}
                </p>
              </div>
            </>
          )}
        </div>
      </Modal>
    </div>
  );
}

export default BandEvents;
