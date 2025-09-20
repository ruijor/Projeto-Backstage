import React, { useEffect, useState, useRef } from "react";
import { useNavigate, useParams } from "react-router-dom";
import Calendar from "react-calendar";
import "react-calendar/dist/Calendar.css";
import Menu from "../components/TopMenu";
import api from "../utils/api";
import {
  GetSpecificEventBanner,
  GetUrlsFromMediaList,
  GetSpecificUserProfile,
  GetLocationDetails,
  GetSpecificUserInfo,
  GetServicesByLocality,
  GetSpecificBandInfo, 
  GetBandProfileImage
} from "../utils/services";
import "../styles/EventDetailsAdmin.css";
import noImage from "../assets/noimage.jpeg";
import { Pencil, ImagePlus, CornerUpLeft, UserPlus2, DoorOpen, X, Copy } from "lucide-react";
import { isAuthenticated } from "../utils/auth";
import ToastAlert from "../components/ToastAlert";

const EventDetailsAdmin = () => {
  const navigate = useNavigate();
  const { eventId } = useParams();
  const [event, setEvent] = useState(null);
  const [ownerInfo, setOwnerInfo] = useState(null);
  const [ownerPhoto, setOwnerPhoto] = useState(noImage);
  const [bannerUrl, setBannerUrl] = useState(noImage);
  const [participants, setParticipants] = useState([]);
  const [location, setLocation] = useState(null);
  const [eventRating, setEventRating] = useState({ average: 0, total: 0 });
  const [services, setServices] = useState([]);
  const [showEntryStep, setShowEntryStep] = useState("none");
  const [entryType, setEntryType] = useState(null);
  const [participantList, setParticipantList] = useState([]);
  const [isEditing, setIsEditing] = useState(false);
  const [editedEvent, setEditedEvent] = useState({ name: "", startDate: "", endDate: "" });
  const [removalMode, setRemovalMode] = useState(false);
  const fileInputRef = useRef(null);
  const [bannerMediaId, setBannerMediaId] = useState(null);
  const [selectedParticipantId, setSelectedParticipantId] = useState(null);
  const [selectedParticipantType, setSelectedParticipantType] = useState(null);
  const [pendingRequests, setPendingRequests] = useState([]);
  const [showRequestsPopup, setShowRequestsPopup] = useState(false);
  const [userServices, setUserServices] = useState([]);
  const [selectedServiceId, setSelectedServiceId] = useState(null);
  const [pendingParticipants, setPendingParticipants] = useState([]);
  const [pendingEventDetails, setPendingEventDetails] = useState({});
  const [eventServices, setEventServices] = useState([]);
  const [loadingServices, setLoadingServices] = useState(true);
  const [loadingParticipants, setLoadingParticipants] = useState(true);
  const [loadingBanner, setLoadingBanner] = useState(true);
  const [loadingOwner, setLoadingOwner] = useState(true);
  const [userBands, setUserBands] = useState([]);
  const [selectedBandId, setSelectedBandId] = useState(null);
  const [filterType, setFilterType] = useState("all");
  const [toast, setToast] = useState({ message: "", type: "error", show: false });

  const user = JSON.parse(localStorage.getItem("userData"));

    const fetchEvent = async () => {
      try {
        const token = localStorage.getItem("authToken");
        const headers = { Authorization: `Bearer ${token}` };

        const res = await api.get(`/Event/${eventId}`, { headers });
        setEvent(res.data);

        const bannerList = await GetSpecificEventBanner(eventId, token);
        if (bannerList.length > 0) {
          setBannerMediaId(bannerList[0].id);
        }

        const loc = await api.get(`/Location/${res.data.locationId}`, { headers });
        setLocation(loc.data);

        const participantsRes = await api.get(`/EventParticipant/event/${eventId}`, { headers });
        setParticipantList(participantsRes.data);

        const participantListRaw = participantsRes.data;

        const userOrBandParticipants = participantsRes.data.filter(
          (p) => (p.entityType === "user" || p.entityType === "band") && p.accepted === true
        );

        const serviceParticipants = participantsRes.data.filter(
          (p) => p.entityType === "service" && p.accepted === true
        );

        setLoadingParticipants(true);
        const enrichedUsers = await Promise.all(userOrBandParticipants.map(async (p) => {
          if (p.entityType === "user") {
            const userInfo = await GetSpecificUserInfo(p.entityId, token);
            const profileId = await GetSpecificUserProfile(p.entityId, token);
            let photo = noImage;
            if (profileId !== 0) {
              const res = await api.get(`/Media/url`, {
                headers,
                params: { id: profileId },
              });
              photo = res.data?.url || noImage;
            }

            return {
              ...userInfo,
              entityId: p.entityId,
              type: p.entityType,
              photo,
            };
          } else if (p.entityType === "band") {
            const bandInfo = await GetSpecificBandInfo(p.entityId, token);
            const profileId = await GetBandProfileImage(p.entityId, token);
            let photo = noImage;
            if (profileId !== 0) {
              const res = await api.get(`/Media/url`, {
                headers,
                params: { id: profileId },
              });
              photo = res.data?.url || noImage;
            }

            return {
              name: bandInfo.name,
              entityId: p.entityId,
              type: "band",
              photo,
            };
          }
        }));

        setParticipants(enrichedUsers);
         setLoadingParticipants(false);

        const pending = participantsRes.data.filter(
          (p) => ["user", "band", "service"].includes(p.entityType) && p.accepted === false
        );

        const enriched = await Promise.all(pending.map(async (p) => {
          try {
            if (p.entityType === "service") {
              const serviceRes = await api.get(`/Service/${p.entityId}`, { headers });
              const mediaListRes = await api.get(`/Media/list`, {
                headers,
                params: { entityId: p.entityId, entityType: "service" }
              });

              let banner = noImage;
              if (mediaListRes.data.length > 0) {
                const mediaId = mediaListRes.data[0].id;
                const mediaUrlRes = await api.get(`/Media/url`, {
                  headers,
                  params: { id: mediaId }
                });
                banner = mediaUrlRes.data.url;
              }

              const userRes = await api.get(`/User/${serviceRes.data.owner}`, { headers });

              return {
                ...p,
                description: serviceRes.data.description,
                banner,
                ownerName: `${userRes.data.firstName} ${userRes.data.lastName}`
              };
            } else if (p.entityType === "band") {
              const bandRes = await api.get(`/Band/${p.entityId}`, { headers });
              const mediaListRes = await api.get(`/Media/list`, {
                headers,
                params: { entityId: p.entityId, entityType: "band" }
              });

              let photo = noImage;
              if (mediaListRes.data.length > 0) {
                const mediaId = mediaListRes.data[0].id;
                const mediaUrlRes = await api.get(`/Media/url`, {
                  headers,
                  params: { id: mediaId }
                });
                photo = mediaUrlRes.data.url;
              }

              return {
                ...p,
                name: bandRes.data.name,
                photo
              };
            } else {
              const userRes = await api.get(`/User/${p.entityId}`, { headers });
              const mediaListRes = await api.get(`/Media/list`, {
                headers,
                params: { entityId: p.entityId, entityType: "user-profilepic" }
              });

              let profilePic = noImage;
              if (mediaListRes.data.length > 0) {
                const mediaId = mediaListRes.data[0].id;
                const mediaUrlRes = await api.get(`/Media/url`, {
                  headers,
                  params: { id: mediaId }
                });
                profilePic = mediaUrlRes.data.url;
              }

              return {
                ...p,
                name: `${userRes.data.firstName} ${userRes.data.lastName}`,
                photo: profilePic
              };
            }
          } catch (err) {
            return { ...p, name: "Erro", photo: noImage };
          }
        }));

        setPendingRequests(enriched);

        const ownerId = res.data.owner;
        if (ownerId) {
          setLoadingOwner(true);
          const owner = await GetSpecificUserInfo(ownerId, token);
          setOwnerInfo(owner);

          const profileMediaId = await GetSpecificUserProfile(ownerId, token);
          if (profileMediaId !== 0) {
            const mediaUrlRes = await api.get("/Media/url", {
              headers,
              params: { id: profileMediaId }
            });
            setOwnerPhoto(mediaUrlRes.data?.url || noImage);
          }
          setLoadingOwner(false);
        }

        const serviceList = await GetServicesByLocality(loc.data.locality, token);
        setServices(serviceList);

        const serviceRes = await api.get(`/Service/event/${eventId}`, { headers });
        let allRatings = [];
        for (const service of serviceRes.data) {
          const bookings = await api.get(`/Booking/service/${service.id}`, { headers });
          const ratings = bookings.data
            .map((b) => b.ratingScore)
            .filter((r) => typeof r === "number");
          allRatings.push(...ratings);
        }

        const total = allRatings.length;
        const avg = total > 0 ? (allRatings.reduce((a, b) => a + b, 0) / total).toFixed(1) : 0;
        setEventRating({ average: avg, total });


      } catch (err) {

      }
    };

  useEffect(() => {
    if (!isAuthenticated()) {
      setToast({
        message: "Sessão expirada. Por favor, inicie sessão novamente.",
        type: "error",
        show: true,
      });
      navigate("/login");
      return;
    }

  fetchEventServices();
  fetchEventData();
  fetchEvent();
}, []);

  const fetchEventData = async () => {
    const token = localStorage.getItem("authToken");
    try {
      setLoadingBanner(true);
      const res = await api.get(`/Event/${eventId}`);
      setEvent(res.data);
      setEditedEvent({
        name: res.data.name,
        startDate: res.data.startDate,
        endDate: res.data.endDate,
      });

      const mediaList = await api.get(`/Media/list`, {
        params: { entityId: eventId, entityType: "Event" },
        headers: { Authorization: token },
      });
      const banner = mediaList.data.find((m) => m.mediaType === "image");
      if (banner) {
        setBannerMediaId(banner.id);
        const bannerUrlRes = await api.get(`/Media/url`, {
          params: { id: banner.id },
          headers: { Authorization: token },
        });
        setBannerUrl(bannerUrlRes.data.url);
      }
    } catch (err) {
      setToast({ message: "Erro ao carregar dados do evento. Por favor, tente novamente.", type: "error", show: true });
    } finally {
        setLoadingBanner(false);
      }
  };
  
const fetchPendingRequests = async () => {
  try {
    const token = localStorage.getItem("authToken");
    const headers = { Authorization: `Bearer ${token}` };

    const response = await api.get("/EventParticipant", { headers });

    const pendentes = response.data.filter(
      (p) => p.accepted === false && p.eventId === parseInt(eventId)
    );

    const enrichedPending = await Promise.all(
      pendentes.map(async (req) => {
        try {
          if (req.entityType === "service") {
            const serviceRes = await api.get(`/Service/${req.entityId}`, { headers });
            const service = serviceRes.data;

            const mediaListRes = await api.get(`/Media/list`, {
              headers,
              params: { entityId: service.id, entityType: "service" }
            });

            let banner = noImage;
            if (mediaListRes.data.length > 0) {
              const mediaId = mediaListRes.data[0].id;
              const mediaUrlRes = await api.get(`/Media/url`, {
                headers,
                params: { id: mediaId }
              });
              banner = mediaUrlRes.data.url;
            }

          const userRes = await api.get(`/User/${service.owner}`, { headers });
            return {
              ...req,
              description: service.description,
              banner,
              ownerName: `${userRes.data.name} ${userRes.data.surname}`
            };
          } else if (req.entityType === "band") {
            const bandRes = await api.get(`/Band/${req.entityId}`, { headers });

            const mediaListRes = await api.get(`/Media/list`, {
              headers,
              params: { entityId: req.entityId, entityType: "band" }
            });

            let photo = noImage;
            if (mediaListRes.data.length > 0) {
              const mediaId = mediaListRes.data[0].id;
              const mediaUrlRes = await api.get(`/Media/url`, {
                headers,
                params: { id: mediaId }
              });
              photo = mediaUrlRes.data.url;
            }

            return {
              ...req,
              name: bandRes.data.name|| "Sem nome",
              photo
            };
          } else {
            const userRes = await api.get(`/User/${req.entityId}`, { headers });
            const user = userRes.data;

            const mediaListRes = await api.get(`/Media/list`, {
              headers,
              params: { entityId: req.entityId, entityType: "user-profilepic" }
            });

            let profilePic = noImage;
            if (mediaListRes.data.length > 0) {
              const mediaId = mediaListRes.data[0].id;
              const mediaUrlRes = await api.get(`/Media/url`, {
                headers,
                params: { id: mediaId }
              });
              profilePic = mediaUrlRes.data.url;
            }

            return {
              ...req,
              name: `${user.name} ${user.surname}` || "Sem Nome",
              photo: profilePic
            };
          }
        } catch (err) {
          return { ...req, name: "Erro", photo: noImage };
        }
      })
    );

    setPendingRequests(enrichedPending);
  } catch (err) {
    setToast({ message: "Erro ao carregar pedidos. Tente novamente.", type: "error", show: true });
  }
};


const fetchEventServices = async () => {
  try {
    setLoadingServices(true);
    const token = localStorage.getItem("authToken");
    const headers = { Authorization: `Bearer ${token}` };

    const res = await api.get(`/EventParticipant/event/${eventId}`, { headers });
    
    const serviceParticipants = res.data.filter(
      (p) => p.entityType === "service" && p.accepted === true
    );

    const enriched = await Promise.all(serviceParticipants.map(async (p) => {
      try {
        const serviceRes = await api.get(`/Service/${p.entityId}`, { headers });
        const service = serviceRes.data;

        const mediaRes = await api.get("/Media/list", {
          headers,
          params: { entityId: service.id, entityType: "service" }
        });

        let banner = noImage;
        if (mediaRes.data.length > 0) {
          const mediaId = mediaRes.data[0].id;
          const urlRes = await api.get("/Media/url", {
            headers,
            params: { id: mediaId }
          });
          banner = urlRes.data.url;
        }

        return {
          id: service.id,
          owner: service.owner,
          description: service.description,
          banner
        };
      } catch (err) {
        setToast({ message: "Erro ao carregar serviço.", type: "warning", show: true });
        return null;
      }
    }));

    const validServices = enriched.filter((s) => s !== null);
    setEventServices(validServices);
  } catch (err) {
    setToast({ message: "Erro ao buscar serviços do evento.", type: "error", show: true });
  } finally {
    setLoadingServices(false);
  }
};


  const fetchParticipants = async () => {
    const token = localStorage.getItem("authToken");
    const res = await api.get("/EventParticipant", {
      headers: { Authorization: token }
    });

    {pendingRequests.length > 0 ? pendingRequests.map((req, idx) => (
    <div key={idx} className="request-card">
      {req.entityType === "service" ? (
        <>
          <img
            src={req.banner || noImage}
            alt={req.description}
            className="service-card-image"
          />
          <div className="service-card-info">
            <p><strong>{req.description}</strong></p>
            <p>Prestado por: {req.ownerName || "Desconhecido"}</p>
          </div>
        </>
      ) : (
        <>
          <img
            src={req.photo || noImage}
            alt={req.name}
            className="request-avatar"
            style={{ borderRadius: "50%" }}
          />
          <p className="request-name">{req.name}</p>
        </>
      )}

      <div className="request-buttons">
        <button className="btn-accept" onClick={() => handleAcceptRequest(req.entityId, req.entityType)}>Aceitar</button>
        <button className="btn-decline" onClick={() => handleDeclineRequest(req.entityId, req.entityType)}>Recusar</button>
      </div>
    </div>
  )) : (
    <p className="no-requests-msg">Nenhum pedido pendente.</p>
  )}

  const eventParticipants = res.data.filter(p => p.eventId === parseInt(eventId));

  const enriched = await Promise.all(eventParticipants.map(async (ep) => {
    try {
      const user = await api.get(`/${ep.entityType}/${ep.entityId}`, {
        headers: { Authorization: token }
      });

      return {
        ...ep,
        name: user.data.name,
        photo: user.data.photo,
      };
    } catch {
      return { ...ep, name: "Desconhecido" };
    }
  }));

  setParticipants(enriched);
};


  const scrollRef = useRef();
  const scrollCarousel = (dir) => {
    if (scrollRef.current) {
      scrollRef.current.scrollBy({ left: dir * 150, behavior: "smooth" });
    }
  };

  const validStart = event?.startDate ? new Date(event.startDate) : null;
  const validEnd = event?.endDate ? new Date(event.endDate) : null;

  const buildMapUrl = () => {
    if (location?.street && location?.district) {
      const addr = `${location.street}, ${location.district}`;
      return `https://www.google.com/maps?q=${encodeURIComponent(addr)}&z=15&output=embed`;
    }
    return "";
  };

  const handleJoinClick = async () => {
  const now = new Date();
  const eventEnd = new Date(event?.endDate);
  if (now > eventEnd) {
    setToast({
      message: "Este evento já terminou. Não é possível participar.",
      type: "error",
      show: true,
    });
    return;
  }

  const token = localStorage.getItem("authToken");
  const headers = { Authorization: `Bearer ${token}` };

  try {
    const bandMembersRes = await api.get("/BandMember", { headers });
    const myBands = bandMembersRes.data.filter(m => m.userId === user.id && m.founder);

    const allBandsRes = await api.get("/Band", { headers });
    const ownedBands = allBandsRes.data.filter(b => myBands.some(m => m.bandId === b.id));
    setUserBands(ownedBands);

    const servicesRes = await api.get("/Service", { headers });
    const ownedServices = servicesRes.data.filter(s => s.owner === user.id);
    setUserServices(ownedServices);

    setShowEntryStep("chooseType");

  } catch (err) {
    setToast({
      message: "Erro ao verificar candidatura.",
      type: "error",
      show: true,
    });
  }
};

 const handleAcceptRequest = async (entityId, entityType) => {
  const token = localStorage.getItem("authToken");
  try {
    await api.put(`/EventParticipant`, 
      {
        eventId: parseInt(eventId),
        entityId,
        entityType,
        accepted: true,
        public: true
      },
      {
        headers: { Authorization: `Bearer ${token}` },
        params: { eventId: parseInt(eventId), entityId, entityType }
      }
    );

    setPendingRequests(prev => prev.filter(p => !(p.entityId === entityId && p.entityType === entityType)));

    setToast({ message: "Pedido aceite com sucesso!", type: "success", show: true });
    await fetchEvent(); 

  } catch (err) {
    setToast({
      message: "Erro ao aceitar pedido.",
      type: "error",
      show: true,
    });
  }
};


const handleDeclineRequest = async (entityId, entityType) => {
  const token = localStorage.getItem("authToken");
  try {
    await api.delete(`/EventParticipant/${eventId}/${entityId}/${entityType}`, {
      headers: { Authorization: token }
    });
    setPendingRequests(prev => prev.filter(p => p.entityId !== entityId || p.entityType !== entityType));

    setToast({ message: "Pedido recusado com sucesso!", type: "success", show: true });

  } catch (err) {
    setToast({ message: "Erro ao recusar pedido.", type: "error", show: true });
  }
};


const [showInvitePopup, setShowInvitePopup] = useState(false);
const [copied, setCopied] = useState(false);

const handleCopy = () => {
  navigator.clipboard.writeText(window.location.href);
  setCopied(true);
  setTimeout(() => setCopied(false), 2000);
};

const handleConfirmEntry = async () => {
  const token = localStorage.getItem("authToken");
  const headers = { Authorization: `Bearer ${token}` };

  try {
    let entityIdToSend;

    if (entryType === "service") {
      if (!selectedServiceId) {
        setToast({
            message: "Escolha uma banda primeiro.",
            type: "warning",
            show: true,
          });
        return;
      }
      entityIdToSend = selectedServiceId;
    } else if (entryType === "band") {
      if (!selectedBandId) {
        setToast({
            message: "Escolha um serviço primeiro.",
            type: "warning",
            show: true,
          });
        return;
      }
      entityIdToSend = selectedBandId;
    } else {
      entityIdToSend = user.id;
    }

    const alreadyInvolved = participantList.some((p) => {
    const isAcceptedOrPending = p.accepted !== false;

    if (p.entityType === "user" && p.entityId === user.id && isAcceptedOrPending) return true;

    if (p.entityType === "band" && isAcceptedOrPending) {
      return userBands.some(b => b.id === p.entityId);
    }

    if (p.entityType === "service" && isAcceptedOrPending) {
      return userServices.some(s => s.id === p.entityId);
    }

    return false;
  });

    if (alreadyInvolved) {
      setShowEntryStep("alreadyIn");
      return;
    }

const conflictingRequest = participantList.find((p) => {
  const isPendingOrAccepted = p.accepted === true || p.accepted === false;

  if (entryType === "user" && p.entityType === "band") {
    return userBands.some(b => b.id === p.entityId) && isPendingOrAccepted;
  }
  if (entryType === "band" && p.entityType === "user") {
    return p.entityId === user.id && isPendingOrAccepted;
  }

  if (p.entityType === entryType && p.entityId === entityIdToSend && isPendingOrAccepted) {
    return true;
  }

  return false;
});

if (conflictingRequest) {
  if (
    (entryType === "user" && conflictingRequest.entityType === "band") ||
    (entryType === "band" && conflictingRequest.entityType === "user")
  ) {
    setShowEntryStep("alreadyRequested");
    return;
  }

  if (conflictingRequest.accepted) {
    setShowEntryStep("alreadyIn");
  } else {
    setShowEntryStep("alreadyRequested");
  }
  return;
} 

    await api.post(
      "/EventParticipant",
      {
        eventId: parseInt(eventId),
        entityId: entityIdToSend,
        entityType: entryType,
        accepted: false,
      },
      { headers }
    );

     setToast({ message: "Pedido enviado com sucesso!", type: "success", show: true });
    
    setTimeout(() => {
  window.location.reload();
}, 500);

    setShowEntryStep("success");
  } catch (err) {
    setToast({
      message: "Ocorreu um erro ao tentar entrar no evento.",
      type: "error",
      show: true,
    });
  }
};

const toggleEditMode = () => {
  setIsEditing(!isEditing);
  setRemovalMode(!removalMode);
};

const handleSaveChanges = async () => {
  try {
    const token = localStorage.getItem("authToken");
    await api.put(`/Event/${eventId}`, {
      name: editedEvent.name,
      startDate: editedEvent.startDate,
      endDate: editedEvent.endDate,
      locationId: event.locationId,
      type: event.type,
      bandLimit: event.bandLimit,
      owner: event.owner,
    });
    setIsEditing(false);
    setRemovalMode(false);

    setToast({ message: "Dados atualizados com sucesso!", type: "success", show: true });

    setTimeout(() => {
      window.location.reload();
    }, 600);

  } catch (err) {
    setToast({
      message: "Erro ao salvar alterações.",
      type: "error",
      show: true,
    });
  }
};

const handleRemoveParticipant = async (entityId, entityType) => {
  const token = localStorage.getItem("authToken");
  try {
    await api.delete(`/EventParticipant/${eventId}/${entityId}/${entityType}`, {
      headers: { Authorization: token }
    });
    setParticipants(prev => prev.filter(p => !(p.entityId === entityId && p.entityType === entityType)));
  } catch (err) {
    setToast({
      message: "Erro ao remover participante.",
      type: "error",
      show: true,
    });
  }
};

const handleBannerClick = () => {
  if (isEditing && fileInputRef.current) {
    fileInputRef.current.click();
  }
};



const handleBannerChange = async (e) => {
  const file = e.target.files[0];
  if (!file || !bannerMediaId) return;

  const allowedTypes = ["image/jpeg", "image/png"];
  if (!allowedTypes.includes(file.type)) {
    setToast({
        message: "Apenas ficheiros .jpg ou .png são permitidos.",
        type: "error",
        show: true,
      });
    return;
  }

  const token = localStorage.getItem("authToken");
  const formData = new FormData();
  formData.append("MediaType", "image");
  formData.append("EntityType", "Event-profilepic");
  formData.append("File", file);

  try {
    await api.put(`/Media/${bannerMediaId}`, formData, {
      headers: {
        "Content-Type": "multipart/form-data",
        Authorization: token,
      },
    });
    window.location.reload();
  } catch (err) {
   setToast({ message: "Erro ao atualizar imagem do evento.", type: "error", show: true });
  }
};

  const closePopup = () => {
    setShowEntryStep("none");
    setEntryType(null);
  };

  if (!event){
    return(

      <div className="perfil-musico-page">
        <div className="loading-container">
          <div className="spinner"></div>
          <div>A carregar evento...</div>
        </div>
      </div>

    );
 }   

  return (
    <div className="event-details-wrapper">
      <Menu />

      {toast.show && (
      <ToastAlert
        message={toast.message}
        type={toast.type}
        onClose={() => setToast({ ...toast, show: false })}
      />
    )}

      {showEntryStep !== "none" && (
        <div className="entry-overlay">
          <div className="entry-popup enlarged">
            <button className="close-button" onClick={closePopup}><X /></button>
            {showEntryStep === "chooseType" && (
              <>
                <h4>Deseja entrar em Solo ou como Banda?</h4>
                <div className="entry-options">
                  {user?.id !== event.owner ? (
                    <>
                  <button onClick={() => { setEntryType("user"); setShowEntryStep("confirm"); }}>Solo</button>
                  <button onClick={async () => { setEntryType("band");
                    const token = localStorage.getItem("authToken");
                    try {
                      const membersRes = await api.get("/BandMember", {
                        headers: { Authorization: `Bearer ${token}` }
                      });

                      const myBands = membersRes.data.filter(m => m.userId === user.id && m.founder === true);

                      const allBandsRes = await api.get("/Band", {
                        headers: { Authorization: `Bearer ${token}` }
                      });

                      const ownedBands = allBandsRes.data.filter(b =>
                        myBands.some(m => m.bandId === b.id)
                      );

                      const enrichedBands = await Promise.all(ownedBands.map(async (b) => {
                        try {
                          const mediaRes = await api.get("/Media/list", {
                            headers: { Authorization: `Bearer ${token}` },
                            params: { entityId: b.id, entityType: "band" }
                          });

                          let banner = noImage;
                          if (mediaRes.data.length > 0) {
                            const mediaId = mediaRes.data[0].id;
                            const urlRes = await api.get("/Media/url", {
                              headers: { Authorization: `Bearer ${token}` },
                              params: { id: mediaId }
                            });
                            banner = urlRes.data.url;
                          }

                          return { ...b, banner };
                        } catch {
                          return { ...b, banner: noImage };
                        }
                      }));

                      setUserBands(enrichedBands);
                      setShowEntryStep("chooseBand");
                    } catch (err) {
                      setToast({
                        message: "Erro ao carregar bandas.",
                        type: "error",
                        show: true,
                      });
                    }
                  }}>Banda</button>
                  </>
                  ) : null}
                    <button onClick={async () => {
                      setEntryType("service");
                      const token = localStorage.getItem("authToken");
                      try {
                        const res = await api.get("/Service", {
                          headers: { Authorization: `Bearer ${token}` }
                        });
                        const owned = res.data.filter(s => s.owner === user.id);

                        const enriched = await Promise.all(owned.map(async (s) => {
                          try {
                            const mediaList = await api.get("/Media/list", {
                              headers: { Authorization: `Bearer ${token}` },
                              params: {
                                entityId: s.id,
                                entityType: "service"
                              }
                            });

                            if (mediaList.data.length > 0) {
                              const mediaId = mediaList.data[0].id;
                              const mediaUrl = await api.get("/Media/url", {
                                headers: { Authorization: `Bearer ${token}` },
                                params: { id: mediaId }
                              });
                              return { ...s, bannerUrl: mediaUrl.data.url };
                            }
                          } catch (err) {
                            setToast({ message: "Erro ao buscar imagem do serviço.", type: "warning", show: true });
                          }

                          return { ...s, bannerUrl: noImage };
                        }));

                        setUserServices(enriched);
                        setShowEntryStep("chooseService");
                      } catch (err) {
                        setToast({
                          message: "Erro ao carregar serviços.",
                          type: "error",
                          show: true,
                        });
                      }
                    }}>
                      Serviço
                    </button>
                </div>
              </>
            )}

            {showEntryStep === "chooseService" && (
            <>
              <h4>Escolha um serviço para participar:</h4>
              <div className="PEvent-service-list-scroll">
                {userServices.length > 0 ? (
                  userServices.map((s) => (
                    <div
                      key={s.id}
                      className={`PEvent-service-card ${selectedServiceId === s.id ? "selected" : ""}`}
                      onClick={() => {
                        setSelectedServiceId(s.id);
                        setShowEntryStep("confirm");
                      }}
                    >
                      <img
                        src={s.bannerUrl}
                        className="PEvent-service-card-image"
                      />
                      <p>{s.description || "Sem descrição disponível."}</p>
                    </div>
                  ))
                ) : (
                  <p>Não tem serviços registados.</p>
                )}
              </div>
            </>
          )}

          {showEntryStep === "chooseBand" && (
            <>
              <h4>Escolha uma banda para participar:</h4>
              <div className="PEvent-service-list-scroll">
                {userBands.length > 0 ? (
                  userBands.map((b) => (
                    <div
                      key={b.id}
                      className={`PEvent-service-card ${selectedBandId === b.id ? "selected" : ""}`}
                      onClick={() => {
                        setSelectedBandId(b.id);
                        setShowEntryStep("confirm");
                      }}
                    >
                      <img src={b.banner} className="PEvent-service-card-image" />
                      <p>{b.name || "Sem nome"}</p>
                    </div>
                  ))
                ) : (
                  <p>Não é fundador de nenhuma banda.</p>
                )}
              </div>
            </>
          )}

            {showEntryStep === "confirm" && (
              <>
                <h4>Confirmar Seleção</h4>
                <p>Participar como {entryType === "user" ? "Solo" : entryType === "band" ? "Banda" : "Serviço"}?</p>
                <div className="entry-options">
                  <button onClick={handleConfirmEntry}>Sim</button>
                  <button onClick={closePopup}>Não</button>
                </div>
              </>
            )}


            {showEntryStep === "success" && (
              <>
                <h4>Sucesso!</h4>
                <p>Pedido de participação enviado!</p>
                <button onClick={closePopup}>OK</button>
              </>
            )}

            {showEntryStep === "alreadyRequested" && (
              <>
                <h4>Pedido já enviado!</h4>
                <p>Já tens um pedido pendente.</p>
                <button onClick={closePopup}>OK</button>
              </>
            )}

            {showEntryStep === "alreadyIn" && (
              <>
                <h4>Já participou neste evento</h4>
                <p>Não pode participar mais de uma vez como {entryType === "user" ? "solo" : entryType === "band" ? "banda" : "serviço"}. </p>
                <button onClick={closePopup}>OK</button>
              </>
            )}
          </div>
        </div>
      )}

      {showInvitePopup && (
        <div className="entry-overlay">
          <div className="invite-popup">
            <button className="close-button" onClick={() => setShowInvitePopup(false)}><X /></button>
            <h4>Link para convite:</h4>
            <input type="text" readOnly value={window.location.href} />
            <button className="copy-btn" onClick={handleCopy}><Copy size={18} /> {copied ? "Copiado" : "Copiar"}</button>
          </div>
        </div>
      )}

{showRequestsPopup && (
  <div className="entry-overlay">
    <div className="requests-popup">
      <button className="close-button" onClick={() => setShowRequestsPopup(false)}>
        <X size={20} />
      </button>
      <h4 className="popup-title">Pedidos de Participação</h4>

      <div className="Eventfilter-buttons">
        <button onClick={() => setFilterType("all")} className={filterType === "all" ? "active" : ""}>Todos</button>
        <button onClick={() => setFilterType("user")} className={filterType === "user" ? "active" : ""}>Solo</button>
        <button onClick={() => setFilterType("band")} className={filterType === "band" ? "active" : ""}>Banda</button>
        <button onClick={() => setFilterType("service")} className={filterType === "service" ? "active" : ""}>Serviço</button>
      </div>

      <div className="requests-scroll">
        {pendingRequests.filter(req => filterType === "all" || req.entityType === filterType).length > 0 ? (
          pendingRequests
            .filter(req => filterType === "all" || req.entityType === filterType)
            .map((req, idx) => (
              <div key={idx} className="request-card">
                {req.entityType === "service" ? (
                  <>
                    <img
                      src={req.banner || noImage}
                      alt={req.description}
                      className="service-card-image"
                    />
                    <div className="service-card-info">
                      <p><strong>{req.description}</strong></p>
                      <p>Prestado por: {req.ownerName || "Desconhecido"}</p>
                    </div>
                  </>
                ) : (
                  <>
                    <img
                      src={req.photo || noImage}
                      alt={req.name}
                      className="request-avatar"
                      style={{ borderRadius: "50%" }}
                    />
                    <p className="request-name">{req.name}</p>
                  </>
                )}

                <div className="request-buttons">
                  <button className="btn-accept" onClick={() => handleAcceptRequest(req.entityId, req.entityType)}>Aceitar</button>
                  <button className="btn-decline" onClick={() => handleDeclineRequest(req.entityId, req.entityType)}>Recusar</button>
                </div>
              </div>
            ))
        ) : (
          <p className="no-requests-msg">Nenhum pedido pendente.</p>
        )}
      </div>
    </div>
  </div>
)}

      <div className="event-details-container">
        <div className="event-buttons-bar">
          <div className="event-top-actions">
            {user?.id === event.owner && (
              <button className="btn-edit outlined" onClick={() => { setShowRequestsPopup(true); fetchPendingRequests(); }}>Pedidos</button>
            )}
            <button className="btn-invite outlined" onClick={() => setShowInvitePopup(true)}> <UserPlus2 size={18} /> Partilhar </button>
            {user?.id === event.owner ? (
              <button className="btn-edit outlined" onClick={isEditing ? handleSaveChanges :toggleEditMode}>
                <Pencil size={18} /> {isEditing ? "Concluir" : "Editar"}
              </button>
            ) : (
              new Date() <= new Date(event.endDate) && (
              <button className="btn-join outlined" onClick={handleJoinClick}>
                <DoorOpen size={18} /> Participar
              </button>
              )
            )}
        </div>
      </div>

      <h3 className="eventDetailsAdmin-H3">{isEditing ? (
        <input value={editedEvent.name} onChange={(e) => setEditedEvent({ ...editedEvent, name: e.target.value })} />
      ) : (
        <span>{event.name}</span>
      )}</h3>

      <div className="event-organizer-row">
        <div
          className={`event-banner-image ${isEditing ? "editing" : ""}`}
          onClick={handleBannerClick}
          style={{ cursor: isEditing ? "pointer" : "default" }}
        >
        {loadingBanner ? (
            <div className="sem-eventos"><div className="spinner-homepage" /></div>
         ) : (
          <img src={bannerUrl || noImage} alt="Banner do Evento" />
        )}
          {isEditing && <div className="edit-overlay">Editar Imagem</div>}

          {isEditing && <ImagePlus className="add-media-icon" />}

          <input
            type="file"
            ref={fileInputRef}
            style={{ display: "none" }}
            accept="image/*"
            onChange={handleBannerChange}
          />
        </div>

        <div className="event-organizer-card">
          <h3 className="eventDetailsAdmin-H3">Organizador: </h3>
          <div className="organizer-header">
            {loadingOwner ? (
                  <div className="sem-eventos"><div className="spinner-homepage" /></div>
                ) : (
            <img className="organizer-photo" src={ownerPhoto} alt="Organizador" />
            )}
            {loadingOwner ? (
                  <div className="sem-eventos"><div className="spinner-homepage" /></div>
                ) : (
              <div className="organizer-info">
                <h4>{ownerInfo?.name || "Desconhecido"} {ownerInfo?.surname || ""}</h4>
                <p>{ownerInfo?.age ? `${ownerInfo.age} anos` : ""}</p>
              </div>
                  )}
          </div>
          {loadingOwner ? (
              <div className="sem-eventos"><div className="spinner-homepage" /></div>
          ) : (
          <p className="organizer-description">
            {ownerInfo?.description || "Sem descrição disponível."}
          </p>
          )}
        </div>
      </div>

  <h3 className="eventDetailsAdmin-H3">Participantes registados</h3>

    {loadingParticipants ? (
      <div className="sem-eventos">
        <div className="spinner-homepage" />
      </div>
    ) : (
      <div className="participants-carousel">
      
      <div className="participants-wrapper">
        {participants.length > 0 ? (
          participants
            .filter((p) => p.name && p.name !== "string")
            .map((p, idx) => (
              <div
                className="participant-card highlighted"
                key={idx}
                onClick={() => {
                  if (isEditing) {
                    setSelectedParticipantId(p.entityId);
                    setSelectedParticipantType(p.entityType);
                  } else {
                    if (p.type === "user") {
                      navigate(`/profile/${p.entityId}`);
                    } else if (p.type === "band") {
                      navigate(`/bandprofile/${p.entityId}`);
                    }
                  }
                }}
                style={{
                  position: "relative",
                  border: isEditing && selectedParticipantId === p.entityId ? "2px solid red" : "none",
                  cursor: isEditing ? "default" : "pointer",
                }}
              >
                {(isEditing && selectedParticipantId === p.entityId) && (
                  <button
                    className="remove-participant-btn"
                    onClick={(e) => {
                      e.stopPropagation();
                      handleRemoveParticipant(p.entityId, p.entityType);
                    }}
                    title="Remover participante"
                  >
                    &minus;
                  </button>
                )}
                <img src={p.photo || noImage} alt={p.name || "Participante"} />
                <p className="participant-name">{p.name || "Sem Nome"}</p>
              </div>
            ))
        ) : (
          <p style={{ marginLeft: "1rem" }}>Nenhum participante ainda.</p>
        )}
      </div>
    </div>
    )}

<h3 className="eventDetailsAdmin-H3">Serviços presentes no evento</h3>

<div className="services-scroll-container">
  {loadingServices ?(
    <div className="sem-eventos">
      <div className="spinner-homepage" />
    </div>
  ) : eventServices.length > 0 ? (
    eventServices.map((service, idx) => {
      const isMyService = service.owner === user?.id;

      return (
        <div
          className={`service-card ${isMyService ? "EventMy-service-highlight" : ""}`}
          key={idx}
        >
          <img
            src={service.banner || noImage}
            alt={service.description}
            className="service-card-image"
          />
          <div className="service-card-info">
            <p><strong>{service.description}</strong></p>
            {service.ownerName && <p>Prestado por: {service.ownerName}</p>}
          </div>
        </div>
      );
    })
  ) : (
    <p style={{ marginLeft: "1rem" }}>Nenhum serviço atribuído ainda.</p>
  )}
</div>
        <div className="event-bottom-row">
          <div className="event-block calendar-block">
            {validStart && (
            <Calendar
              value={validStart}
              tileClassName={({ date }) => {
                if (!validStart || !validEnd) return null;

                const current = date.toDateString();
                const start = validStart.toDateString();
                const end = validEnd.toDateString();

                if (start === end && current === start) {
                  return "react-calendar__tile--single";
                } else if (current === start) {
                  return "react-calendar__tile--start";
                } else if (current === end) {
                  return "react-calendar__tile--end";
                } else if (date > validStart && date < validEnd) {
                  return "react-calendar__tile--range";
                }

                return null;
              }}
            />
            )}
            
            <h4>Horário do Evento:</h4>
            
            <p><strong>Início:</strong> {isEditing ? (
              <input type="datetime-local" value={editedEvent.startDate.slice(0, 16)} onChange={(e) => setEditedEvent({ ...editedEvent, startDate: e.target.value })} />
            ) : (
              <span className="time-tag">{validStart?.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}</span>
            )}</p>
            <p><strong>Fim:</strong> {isEditing ? (
              <input type="datetime-local" value={editedEvent.endDate} onChange={(e) => setEditedEvent({ ...editedEvent, endDate: e.target.value })} />
            ) : (
              <span className="time-tag">{validEnd?.toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}</span>
            )}</p>
          </div>

          <div className="event-block map-block">
            <h4>Localização do Evento</h4>
            {location && (
              <>
                <div className="map-location">📍 {location.street}, {location.district}</div>
                <iframe
                  title="Mapa do Evento"
                  loading="lazy"
                  allowFullScreen
                  src={buildMapUrl()}
                  width="100%"
                  height="300"
                  style={{ border: 0 }}
                />
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default EventDetailsAdmin;
