import React, { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Calendar from "react-calendar";
import "react-calendar/dist/Calendar.css";
import Menu from "../components/TopMenu";
import api from "../utils/api";
import { Star, CalendarClock, CalendarRange, Pencil, X, CircleX, CircleCheck, Camera } from 'lucide-react';
import {
  GetStudioDetailsById,
  GetSpecificUserProfile,
  GetSpecificUserInfo,
  GetLocationDetails,
  GetStudioRating,
  GetStudioBookings,
  GetBandProfileImage,
  GetSpecificBandInfo,
  BookingDecision,
  GetSpecificUserBand,
  scheduleStudio,
  submitRating,
  UpdateStudioDetails
} from "../utils/services";
import "../styles/StudioPage.css";
import noImage from "../assets/noimage.jpeg";
import pessoa from "../assets/pessoa.png";

const StudioPage = () => {
  const navigate = useNavigate();
  const token = localStorage.getItem("token");
  const loggedUser = JSON.parse(localStorage.getItem("userData"));
  const { studioId } = useParams();
  const [isEditing, setIsEditing] = useState(false);

  const [studio, setStudio] = useState(null);
  const [studioLocation, setStudioLocation] = useState(null);

  const [showAllBookingsPopup, setshowAllBookingsPopup] = useState(false);
  const [allbookings, setAllBookings] = useState([]);

  const [loading, setLoading] = useState(true);
  const [ownerImage, setOwnerImage] = useState("");
  const [ownerInfo, setOwnerInfo] = useState({});
  const [selectedDate, setSelectedDate] = useState(new Date());
  const [startDateTime, setStartDateTime] = useState("");
  const [endDateTime, setEndDateTime] = useState("");
  const [studioRating, setStudioRating] = useState(null);

  const [sortOrder, setSortOrder] = useState("asc");
  const [clientTypeFilter, setClientTypeFilter] = useState("all");
  const [startDateFilter, setStartDateFilter] = useState("");
  const [endDateFilter, setEndDateFilter] = useState("");

  const [userBookings, setUserBookings] = useState([]);
  const [showUserBookingsPopup, setShowUserBookingsPopup] = useState(false);
  const [userSortOrder, setUserSortOrder] = useState("asc");
  const [userStartDateFilter, setUserStartDateFilter] = useState("");
  const [userEndDateFilter, setUserEndDateFilter] = useState("");

  const [showClientTypePopup, setShowClientTypePopup] = useState(false);
  const [userBands, setUserBands] = useState([]);
  const [showBandSelection, setShowBandSelection] = useState(false);

  const [selectedBookingId, setSelectedBookingId] = useState(null);
  const [showNewPopup, setShowNewPopup] = useState(false);

  const [rating, setRating] = useState("");
  const [reviewText, setReviewText] = useState("");

  const [studioName, setStudioName] = useState("");
  const [priceCoverage, setPriceCoverage] = useState("");

  const handleEdit = () => {
    setIsEditing(true);
    setStudioName(studio?.type || "");
    setPriceCoverage(studio?.priceCoverage || "");
  };

  const handleConclude = async () => {
    try {
      setIsEditing(false);

      await UpdateStudioDetails(
        token,
        studioId,
        studioName,
        priceCoverage,
        loggedUser.locationId,
        loggedUser.id
      );

      // Após a atualização, recarregue a página
      window.location.reload();
    } catch (error) {
      console.error("Erro ao atualizar os detalhes do estúdio:", error);
      // Aqui você pode adicionar um tratamento de erro, como exibir uma mensagem ao usuário
    }
  };


  const renderStars = (rating) => {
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

  const handleShowBookings = async () => {
    setshowAllBookingsPopup(true);

    try {
      const allBookingsforStudio = await GetStudioBookings(studioId, token);

      const bookingsWithClientData = await Promise.all(
        allBookingsforStudio.map(async (booking) => {
          try {
            let name = "Desconhecido";
            let image = pessoa;

            if (booking.clientType === "user") {
              const userInfo = await GetSpecificUserInfo(booking.clientId, token);
              const userProfileId = await GetSpecificUserProfile(booking.clientId, token);

              name = `${userInfo.name} ${userInfo.surname || ""}`;
              if (userProfileId !== 0) {
                const res = await api.get(`/Media/url`, {
                  headers: { Authorization: token },
                  params: { id: userProfileId },
                });
                if (res.data?.url) image = res.data.url;
              }

            } else if (booking.clientType === "band") {
              const bandInfo = await GetSpecificBandInfo(booking.clientId, token);
              const bandImageId = await GetBandProfileImage(booking.clientId, token);

              name = bandInfo.name;
              if (bandImageId !== 0) {
                const res = await api.get(`/Media/url`, {
                  headers: { Authorization: token },
                  params: { id: bandImageId },
                });
                if (res.data?.url) image = res.data.url;
              }
            }

            return {
              ...booking,
              clientName: name,
              clientImage: image,
            };
          } catch (err) {
            console.error("Erro ao buscar dados do cliente:", err);
            return booking;
          }
        })
      );

      setAllBookings(bookingsWithClientData);
    } catch (error) {
      console.error("Erro ao carregar bookings:", error);
    }
  };

  const handleShowUserBookings = async () => {
    setShowUserBookingsPopup(true);

    try {
      const allBookings = await GetStudioBookings(studioId, token);

      // BOOKINGS PESSOAIS
      const personalBookings = allBookings.filter(
        (b) => b.clientType === "user" && b.clientId === loggedUser.id
      );

      // FETCH BANDAS DO USER
      const userBandsData = await GetSpecificUserBand(loggedUser.id, token);

      // Verifica se o user tem bandas fundadas
      const foundedBandIds = userBandsData
          .filter((band) => band.founder === true)
          .map((band) => band.bandId);
      // BOOKINGS DAS BANDAS FUNDADAS PELO USER
      const bandBookings = allBookings.filter(
        (b) => b.clientType === "band" && foundedBandIds.includes(b.clientId)
      );

      const combinedBookings = [...personalBookings, ...bandBookings]

      const enrichedBookings = await Promise.all(
        combinedBookings.map(async (booking) => {
          try {
            let name = "Desconhecido";
            let image = pessoa;

            if (booking.clientType === "user") {
              const userInfo = await GetSpecificUserInfo(booking.clientId, token);
              const userProfileId = await GetSpecificUserProfile(booking.clientId, token);

              name = `${userInfo.name} ${userInfo.surname || ""}`;
              if (userProfileId !== 0) {
                const res = await api.get(`/Media/url`, {
                  headers: { Authorization: token },
                  params: { id: userProfileId },
                });
                if (res.data?.url) image = res.data.url;
              }

            } else if (booking.clientType === "band") {
              const bandInfo = await GetSpecificBandInfo(booking.clientId, token);
              const bandImageId = await GetBandProfileImage(booking.clientId, token);

              name = bandInfo.name;
              if (bandImageId) {
                const res = await api.get(`/Media/url`, {
                  headers: { Authorization: token },
                  params: { id: bandImageId },
                });
                if (res.data?.url) image = res.data.url;
              }
            }

            return { ...booking, clientName: name, clientImage: image };
          } catch (err) {
            console.error("Erro ao enriquecer booking:", err);
            return booking;
          }
        })
      );

      setUserBookings(enrichedBookings);
    } catch (error) {
      console.error("Erro ao carregar bookings do utilizador:", error);
    }
  };


  const updateTimeOnly = (original, newTimeStr) => {
  const [hours, minutes] = newTimeStr.split(":");
  const date = new Date(original);
  date.setHours(Number(hours));
  date.setMinutes(Number(minutes));

  // Formata para "YYYY-MM-DDTHH:mm"
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, "0");
  const day = String(date.getDate()).padStart(2, "0");
  const time = `${String(date.getHours()).padStart(2, "0")}:${String(date.getMinutes()).padStart(2, "0")}`;
  
  return `${year}-${month}-${day}T${time}`;
};

  useEffect(() => {
    const fetchStudioData = async () => {
      try {
        const studioData = await GetStudioDetailsById(studioId, token);
        setStudio(studioData);

        const ratingData = await GetStudioRating(studioId, token);
        setStudioRating(ratingData);

        if(studioData?.locationId){
          const locationInfo = await GetLocationDetails(studioData.locationId, token)
          setStudioLocation(locationInfo);
        }

        if (studioData?.owner) {
          const userInfo = await GetSpecificUserInfo(studioData.owner, token);
          setOwnerInfo(userInfo);

          const profilePicId = await GetSpecificUserProfile(studioData.owner, token);

          if (profilePicId !== 0) {
            const response = await api.get(`/Media/url`, {
              headers: { Authorization: token },
              params: { id: profilePicId },
            });

            if (response.data?.url) {
              setOwnerImage(response.data.url);
            } else {
              setOwnerImage(pessoa);
            }
          } else {
            setOwnerImage(noImage);
          }
        }
      } catch (error) {
        console.error("Erro ao carregar dados do estúdio ou do utilizador:", error);
      } finally {
        setLoading(false);
      }
    };

    fetchStudioData();
  }, [studioId]);

  const buildMapUrl = () => {
    if (studioLocation?.street && studioLocation?.district) {
      const addr = `${studioLocation.street}, ${studioLocation.district}`;
      return `https://www.google.com/maps?q=${encodeURIComponent(addr)}&z=15&output=embed`;
    }
    return "";
  };

  return (
    
    <div className="studio-details-wrapper">


      {showNewPopup && (
        <div className="new-popup-overlay">
          <div className="new-popup-section">
            <button
              className="close-new-section-btn"
              onClick={() => setShowNewPopup(false)}
            >
              <X />
            </button>
            <h4>Review</h4>

            {/* Formulário de Avaliação */}
            <div className="review-section">
              <h5>Deixar: Avaliação</h5>

              <label htmlFor="rating-input">Avaliação (0 - 5):</label>
              <input
                id="rating-input"
                type="number"
                step="1"
                min="0"
                max="5"
                value={rating}
                onChange={(e) => setRating(e.target.value)}
                placeholder=" ..."
                className="review-input"
              />

              <label htmlFor="review-textarea">Comentário:</label>
              <textarea
                id="review-textarea"
                rows="4"
                value={reviewText}
                onChange={(e) => setReviewText(e.target.value)}
                placeholder="Deixe um comentário sobre a tua experiência"
                className="review-textarea"
              />

              <button
                className="submit-review-btn"
                onClick={() => {
                  if (!rating || rating < 0 || rating > 5) {
                    alert("Insira uma avaliação válida entre 0 e 5.");
                    return;
                  }

                  if (!reviewText.trim()) {
                    alert("Por favor, escreva um comentário.");
                    return;
                  }

                  submitRating(selectedBookingId, parseInt(rating), reviewText, token);
                  setShowNewPopup(false);
                  window.location.reload()
                }}
              >
                Enviar
              </button>
            </div>
          </div>
        </div>
      )}

      {/*Escolher se agenda como solo ou banda*/}
      {showClientTypePopup && (
        <div className="entry-overlay">
          <div className="invite-popup">
            <button className="close-button" onClick={() => setShowClientTypePopup(false)}><X /></button>
            <h4>Agendar como:</h4>
            <div style={{ display: 'flex', gap: '1rem', marginTop: '1rem' }}>
              <button
                className="studio-btn-edit outlined"
                onClick={() => {
                  scheduleStudio(studioId, loggedUser.id, "user", startDateTime, endDateTime, token);
                  setShowClientTypePopup(false);
                }}
              >
                Solo
              </button>
              <button
                className="studio-btn-edit outlined"
                onClick={async () => {
                  setShowClientTypePopup(false);
                  try {
                    const bands = await GetSpecificUserBand(loggedUser.id, token);
                    const foundedBands = await Promise.all(
                      bands
                        .filter(b => b.founder)
                        .map(async (band) => {
                          const bandInfo = await GetSpecificBandInfo(band.bandId, token);
                          const bandImageId = await GetBandProfileImage(band.bandId, token);
                          
                          let image = noImage;
                          if (bandImageId) {
                            const res = await api.get(`/Media/url`, {
                              headers: { Authorization: token },
                              params: { id: bandImageId },
                            });
                            if (res.data?.url) image = res.data.url;
                          }

                          return { ...bandInfo, image };
                        })
                    );
                    setUserBands(foundedBands);
                    setShowBandSelection(true);
                  } catch (err) {
                    console.error("Erro ao buscar bandas:", err);
                  }
                }}
              >
                Banda
              </button>
            </div>
          </div>
        </div>
      )}

      {/*lista de bandas para agendar*/}
      {showBandSelection && (
        <div className="band-select-overlay">
          <div className="band-select-modal">
            <button className="band-select-close" onClick={() => setShowBandSelection(false)}>
              <X />
            </button>
            <h4 className="band-select-title">Escolha uma Banda</h4>
            <div className="band-select-scroll">
              {userBands.length === 0 ? (
                <p className="band-select-empty">Não tem bandas disponíveis.</p>
              ) : (
                userBands.map((band) => (
                  <div
                    key={band.bandId}
                    className="band-select-card"
                    onClick={() => scheduleStudio(studioId, band.id, "band", startDateTime, endDateTime, token)}
                  >
                    <img
                      src={band.image || noImage}
                      alt={band.name}
                      className="band-select-avatar"
                    />
                    <span className="band-select-name">{band.name}</span>
                  </div>
                ))
              )}
            </div>
          </div>
        </div>
      )}



      {/*Gestão de bookings*/}
      {showAllBookingsPopup && (
        <div className="entry-overlay">
          <div className="invite-popup">
            <button className="close-button" onClick={() => setshowAllBookingsPopup(false)}><X /></button>
            <h4>Bookings do Estúdio</h4>
            <div className="booking-filters">
              <label>
                Ordem:
                <select value={sortOrder} onChange={(e) => setSortOrder(e.target.value)}>
                  <option value="asc">Crescente</option>
                  <option value="desc">Decrescente</option>
                </select>
              </label>

              <label>
                Tipo:
                <select value={clientTypeFilter} onChange={(e) => setClientTypeFilter(e.target.value)}>
                  <option value="all">Todos</option>
                  <option value="user">Artistas</option>
                  <option value="band">Bandas</option>
                </select>
              </label>

              <label>
                De:
                <input
                  type="date"
                  value={startDateFilter}
                  onChange={(e) => setStartDateFilter(e.target.value)}
                />
              </label>

              <label>
                Até:
                <input
                  type="date"
                  value={endDateFilter}
                  onChange={(e) => setEndDateFilter(e.target.value)}
                />
              </label>
            </div>

            {allbookings.length === 0 ? (
              <p>Sem bookings registados.</p>
            ) : (
              <div className="bookings-scroll-container">
                {allbookings
                  .filter((booking) => {
                    const start = new Date(booking.startDate);
                    const startFilter = startDateFilter ? new Date(startDateFilter) : null;
                    const endFilter = endDateFilter ? new Date(endDateFilter) : null;

                    const matchType =
                      clientTypeFilter === "all" || booking.clientType === clientTypeFilter;
                    const matchStart = !startFilter || start >= startFilter;
                    const matchEnd = !endFilter || start <= endFilter;

                    return matchType && matchStart && matchEnd;
                  })
                  .sort((a, b) => {
                    const diff = new Date(a.startDate) - new Date(b.startDate);
                    return sortOrder === "asc" ? diff : -diff;
                  })
                  .map((booking) => (
                    <div
                      key={booking.id}
                      className={`booking-card ${
                        booking.canceled === true || booking.canceled === 1
                          ? "cancelled-booking"
                          : new Date(booking.startDate) < new Date()
                          ? "past-booking"
                          : "future-booking"
                      }`}
                      style={{ position: "relative" }}
                    >
                      <div className="booking-user-info">
                        <a
                          href={
                            booking.clientType === "band"
                              ? `/bandprofile/${booking.clientId}`
                              : `/profile/${booking.clientId}`
                          }
                          target="_blank"
                          rel="noopener noreferrer"
                        >
                          <img
                            src={booking.clientImage || pessoa}
                            alt="Foto"
                            className="booking-user-img"
                            style={{ cursor: "pointer" }}
                          />
                        </a>
                        <span className="booking-user-name">
                          {booking.clientName || "Cliente Desconhecido"}
                        </span>

                        {/* CANCEL FUTURE BOOKING BUTTON */}
                        {!booking.canceled && new Date(booking.startDate) > new Date() && (
                          <button
                            className="cancel-booking-btn"
                            title="Cancelar booking"
                            onClick={async () => {
                              try {
                                await BookingDecision(token, booking.id, true);
                                setAllBookings((prev) =>
                                  prev.map((b) =>
                                    b.id === booking.id ? { ...b, canceled: true } : b
                                  )
                                );
                              } catch (err) {
                                console.error("Erro ao cancelar booking:", err);
                                alert("Erro ao cancelar booking.");
                              }
                            }}
                          >
                            <CircleX size={16} />
                          </button>
                        )}

                        {/* REVERT PAST BOOKING BUTTON */}
                        {booking.canceled && new Date(booking.startDate) > new Date() && (
                          <button
                            className="revert-booking-btn"
                            title="Reverter cancelamento"
                            onClick={async () => {
                              try {
                                await BookingDecision(token, booking.id, false);
                                setAllBookings((prev) =>
                                  prev.map((b) =>
                                    b.id === booking.id ? { ...b, canceled: false } : b
                                  )
                                );
                              } catch (err) {
                                console.error("Erro ao reverter cancelamento:", err);
                                alert("Erro ao reverter cancelamento.");
                              }
                            }}
                          >
                            <CircleCheck size={16} />
                          </button>
                        )}
                      </div>

                      <div className="booking-times">
                        <p><strong>Início:</strong> {new Date(booking.startDate).toLocaleString()}</p>
                        <p><strong>Fim:</strong> {new Date(booking.endDate).toLocaleString()}</p>
                      </div>
                    </div>
                  ))}
              </div>

            )}
          </div>
        </div>
      )}

      {/*Popup Ver todos os bookings de um utilizador*/}
      {showUserBookingsPopup && (
        <div className="entry-overlay">
          <div className="invite-popup">
            <button className="close-button" onClick={() => setShowUserBookingsPopup(false)}>
              <X />
            </button>
            <h4>Os Meus Bookings</h4>

            <div className="booking-filters">
              <label>
                Ordem:
                <select value={userSortOrder} onChange={(e) => setUserSortOrder(e.target.value)}>
                  <option value="asc">Crescente</option>
                  <option value="desc">Decrescente</option>
                </select>
              </label>

              <label>
                De:
                <input
                  type="date"
                  value={userStartDateFilter}
                  onChange={(e) => setUserStartDateFilter(e.target.value)}
                />
              </label>

              <label>
                Até:
                <input
                  type="date"
                  value={userEndDateFilter}
                  onChange={(e) => setUserEndDateFilter(e.target.value)}
                />
              </label>
            </div>

            {userBookings.length === 0 ? (
              <p>Sem bookings registados.</p>
            ) : (
              <div className="bookings-scroll-container">
                {userBookings.map((booking) => (
                  <div
                    key={booking.id}
                    className={`booking-card ${
                      booking.canceled
                        ? "cancelled-booking"
                        : new Date(booking.startDate) < new Date()
                        ? "past-booking"
                        : "future-booking"
                    }`}
                  >
                    <div className="booking-user-info">
                      <img
                        src={booking.clientImage || pessoa}
                        alt="Foto"
                        className="booking-user-img"
                      />
                      <span className="booking-user-name">{booking.clientName}</span>
                    </div>

                    <div className="booking-times">
                      <p><strong>Início:</strong> {new Date(booking.startDate).toLocaleString()}</p>
                      <p><strong>Fim:</strong> {new Date(booking.endDate).toLocaleString()}</p>
                    </div>

                    {new Date(booking.startDate) < new Date() && (
                      <button
                        className="start-booking-btn"
                        title="Iniciar booking"
                        onClick={() => {
                          setSelectedBookingId(booking.id);
                          setShowUserBookingsPopup(false);
                          setShowNewPopup(true);
                        }}
                      >
                        <Star size={16} />
                      </button>

                    )}
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      )}






      {loading ? (
        <div className="perfil-musico-page">
          <div className="loading-container">
            <div className="spinner"></div>
            <div>A carregar estudio...</div>
          </div>
        </div>
      ) : !studio ? (
        <div className="studio-details-wrapper">
          <Menu />
          <p>Estúdio não encontrado.</p>
        </div>
      ) : (
        <>
          <Menu />
          <div className="studio-details-container">
            <div className="studio-buttons-bar">
              <div className="studio-top-actions">
                {loggedUser?.id === ownerInfo.id && (
                  !isEditing ? (
                    <button className="studio-btn-edit outlined" onClick={handleEdit}>
                      <Pencil size={18} /> Editar
                    </button>
                  ) : (
                    <button className="studio-btn-conclude outlined" onClick={handleConclude}>
                      <CircleCheck size={18} /> Concluir
                    </button>
                  )
                )}
                {loggedUser?.id === ownerInfo.id && (
                  <>
                    <button className="studio-btn-edit outlined" onClick={handleShowBookings}>
                        <CalendarRange size={18} /> Bookings
                    </button>
                  </>
                )}
                {loggedUser?.id !== ownerInfo.id && (
                  <>
                    <button
                      className="studio-btn-edit outlined"
                      onClick={handleShowUserBookings}
                    >
                      <CalendarRange size={18} /> Bookings
                    </button>
                  </>
                )}
              </div>
            </div>

            {!isEditing ? (
              <h3 className="studioDetails-H3">
                <span>{`Estúdio de ${studio.type}`}</span>
              </h3>
            ) : (
              <input
                type="text"
                className="studioDetails-H3-edit"
                value={studioName}
                onChange={(e) => setStudioName(e.target.value)}
              />
            )}

            <div className="studio-organizer-row">
              <div className={`studio-banner-image  ${isEditing ? "editing" : ""}`}>
                <img
                    src={studio.banner || noImage}
                    alt="Banner do studio"
                    style={{ filter: isEditing ? "blur(4px)" : "none" }}
                  />
                  {isEditing && <Camera size={48} className="camera-icon" />}
              </div>

              <div className="studio-organizer-card">
                <h3 className="studioDetails-H3">Dono: </h3>
                <div className="organizer-header">
                  <img
                    className="organizer-photo"
                    src={ownerImage || pessoa}
                    alt="Organizador"
                  />
                  <div className="organizer-info">
                    <h4>
                      {ownerInfo.name || "Desconhecido"}{" "}
                      {ownerInfo.surname || ""}
                    </h4>
                    <p>{ownerInfo.age + " anos" || "Desconhecida"}</p>
                  </div>
                </div>
                <div className="studio-info-organizer">
                  
                  <div className="studio-review-info">
                    {renderStars(studio.rating)}
                    <p>({studio.num_rating} Reviews)</p>
                  </div>

                  {!isEditing ? (
                    <p className="organizer-description">
                      {`${studio.priceCoverage}€ por hora`}
                    </p>
                  ) : (
                    <input
                      type="text"
                      className="organizer-description-edit"
                      value={priceCoverage}
                      onChange={(e) => setPriceCoverage(e.target.value)}
                    />
                  )}

                </div>
              </div>
            </div>

            <div className="studio-bottom-row">
              <div className="studio-block calendar-block">
                
                <Calendar
                    value={selectedDate}
                    onChange={(date) => {
                      setSelectedDate(date);

                      const year = date.getFullYear();
                      const month = String(date.getMonth() + 1).padStart(2, "0");
                      const day = String(date.getDate()).padStart(2, "0");

                      const start = `${year}-${month}-${day}T09:00`;
                      const end = `${year}-${month}-${day}T09:00`;

                      setStartDateTime(start);
                      setEndDateTime(end);
                    }}
                    tileDisabled={({ date }) => {
                      const today = new Date();
                      today.setHours(0, 0, 0, 0);
                      return date < today;
                    }}
                    tileClassName={({ date }) => {
                      const today = new Date();
                      today.setHours(0, 0, 0, 0);
                      return date < today ? "disabled-date" : null;
                    }}
                  />

                      
                {startDateTime && endDateTime && loggedUser?.id !== ownerInfo.id && (
                  <>
                    <h4>Booking</h4>
                    <div className="studio-booking-time-container">
                      <p>
                        <strong>Início:</strong>
                        <input
                          type="time"
                          value={startDateTime.slice(11, 16)}
                          onChange={(e) =>
                            setStartDateTime(updateTimeOnly(startDateTime, e.target.value))
                          }
                        />
                      </p>

                      <p>
                        <strong>Fim:</strong>
                        <input
                          type="time"
                          value={endDateTime.slice(11, 16)}
                          onChange={(e) =>
                            setEndDateTime(updateTimeOnly(endDateTime, e.target.value))
                          }
                        />
                      </p>
                    </div>
                    
                    <button
                      className="studio-btn-edit outlined-agend"
                      onClick={() => setShowClientTypePopup(true)}
                    >
                      <CalendarClock size={24} />
                      Agendar
                    </button>

                  </>
                )}


              </div>

              <div className="studio-block map-block">
                <h4>Localização do Evento</h4>
                <div className="map-location">📍 {studioLocation.street}, {studioLocation.locality}</div>
                <iframe
                  title="Mapa do Evento"
                  loading="lazy"
                  allowFullScreen
                  src={buildMapUrl()}
                  width="100%"
                  height="300"
                  style={{ border: 0 }}
                />
              </div>
            </div>

            <div className="studio-review-row">
              <h1>Reviews</h1>
              <div className="reviews-scroll-wrapper">
                {Array.isArray(studioRating) && studioRating.length > 0 ? (
                  studioRating.map((review, index) => (
                    <div key={index} className="user-review-row">
                      <img
                        className="review-photo"
                        src={pessoa}
                        alt="Utilizador"
                      />
                      <div className="user-review-row">
                        <div className="user-rating">
                          {renderStars(review.ratingScore)}
                        </div>
                        <h3>{review.comment}</h3>
                      </div>
                    </div>
                  ))
                ) : (
                  <p>Sem reviews ainda.</p>
                )}
              </div>
            </div>
          </div>
        </>
      )}
    </div>
  );
};

export default StudioPage;
