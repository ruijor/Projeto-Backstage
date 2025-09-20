import React, { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Plus, Camera } from "lucide-react";
import ToastAlert from "../components/ToastAlert";
import AddMediaModal from "../components/AddMediaModal";
import TextInput from "../components/TextInput";
import AddSkillModal from "../components/AddSkillModal";
import AddProfilePicModal from "../components/AddProfilePicModal";
import api from "../utils/api";
import "../styles/Profile.css";
import "../styles/ServiceCard.css";
import Menu from "../components/TopMenu";
import pessoa from "../assets/pessoa.png";
import LazyGallery from "../components/LazyGallery";
import SkillsGallery from "../components/SkillsGallery";
import EventsParticipant from "../components/EventsParticipant";
import UserBand from "./UserBand";
import AddServiceModal from "../components/AddServiceModal";
import AddStudioModal from "../components/AddStudioModal";
import { useCallback } from "react";
import ServiceCard from "../components/ServiceCard";
import AddEventModal from "../components/AddEventModal";
import noimage from "../assets/noimage.jpeg";
import {
  GetSpecificUserInfo,
  GetSpecificUserProfile,
  GetSpecificUserMedia,
  GetUrlsFromMediaList,
  UploadMedia,
  GetUserSkills,
  AddUserSkill,
  editUserData,
  UploadOrUpdateUserProfilePic,
  GetUserStudios,
  GetUserEvents,
} from "../utils/services";

function Profile() {
  const navigate = useNavigate();
  const { id } = useParams();
  const [userData, setUserData] = useState(null);
  const [profilePicUrl, setProfilePicUrl] = useState("");
  const [error, setError] = useState("");
  const [showError, setShowError] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [mediaUrls, setMediaUrls] = useState([]);
  const [userSkills, setUserSkills] = useState([]);
  const [userStudios, setUserStudios] = useState([]);
  const [isMediaModalOpen, setIsMediaModalOpen] = useState(false);
  const [isSkillModalOpen, setIsSkillModalOpen] = useState(false);
  const [isProfilePicModalOpen, setIsProfilePicModalOpen] = useState(false);
  const [activeTab, setActiveTab] = useState("about");
  const [isEditProfile, setIsEditProfile] = useState(false);
  const [isServiceModalOpen, setIsServiceModalOpen] = useState(false);
  const [userServices, setUserServices] = useState([]);
  const [toast, setToast] = useState({
    message: "",
    type: "error",
    show: false,
  });
  const [isStudioModalOpen, setIsStudioModalOpen] = useState(false);
  const [isEventModalOpen, setIsEventModalOpen] = useState(false);
  const [userEvents, setUserEvents] = useState([]);
  const [location, setLocation] = useState("");
  const [studioBanner, setStudioBanner] = useState([]);

  const loggedUser = JSON.parse(localStorage.getItem("userData"));

  // Edit User Data
  const [firstName, setFirstName] = useState(loggedUser.name);
  const [lastName, setLastName] = useState(loggedUser.surname);
  const [idade, setIdade] = useState(loggedUser.age);
  const [description, setDescription] = useState(loggedUser.description);

  const motivationOptions = [
    { label: "Música", icon: "🎶" },
    { label: "Agendamentos", icon: "📅" },
    { label: "Serviços", icon: "🛠️" },
    { label: "Gerir Eventos", icon: "🎉" },
  ];

  const StudioImage = ({ studio }) => {
  const [imageUrl, setImageUrl] = useState(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchStudioImage = async () => {
      try {
        const token = localStorage.getItem("authToken");

        const listResponse = await api.get("/Media/list", {
          params: {
            entityId: studio.id,
            entityType: "studio-banner",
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
        console.error("Erro ao buscar imagem do estúdio:", err);
      } finally {
        setIsLoading(false);
      }
    };

    fetchStudioImage();
  }, [studio.id]);

  return (
    <div className="studio-image-container">
      {isLoading ? (
        <div className="studio-image-loading">
          <div className="spinner-small"></div>
        </div>
      ) : (
        <img
          src={imageUrl || noimage}
          alt="Imagem do estúdio"
          className="studio-img"
          onError={(e) => {
            e.target.src = noimage;
          }}
        />
      )}
    </div>
  );
};

  const initialMotivation =
    motivationOptions.find((option) => option.label == loggedUser.objective) ||
    motivationOptions[0];

  const [motivation, setMotivation] = useState(initialMotivation);
  const [isOpen, setIsOpen] = useState(false);

  const toggleDropdown = () => setIsOpen(!isOpen);

  const handleSelect = (option) => {
    setMotivation(option);
    setIsOpen(false);
    console.log(motivation);
  };

  const [fieldError, fieldSetError] = useState("");

  const handleTabClick = (tab) => {
    setActiveTab(tab);
    setIsEditProfile(false);
    setIsMediaModalOpen(false);
    setIsSkillModalOpen(false);
    setIsServiceModalOpen(false);
    setIsProfilePicModalOpen(false);
  };

  const handleEditProfileClick = () => {
    setIsEditProfile(true);
  };

  const EditData = async () => {
    const newErrors = {};

    const idadeRegex = /^\d*$/;
    if (isNaN(idade) || !idadeRegex.test(idade))
      newErrors.idade = "Este campo só aceita numeros";

    if (idade < 16 || idade > 110)
      newErrors.idade = "Idade Inválida. Deve ter entre 16 e 110 anos";

    if (Object.keys(newErrors).length > 0) {
      fieldSetError(newErrors);
      return;
    }

    const userData = {
      firstName,
      lastName,
      age: parseInt(idade, 10),
      description,
      motivation: motivation.label,
    };

    try {
      const updatedData = await editUserData(id, userData);
      setToast({
        message: "Dados atualizados com sucesso!",
        type: "success",
        show: true,
      });
      setTimeout(() => {
        window.location.reload();
      }, 500);
    } catch (error) {
      setToast({
        message:
          "Erro ao atualizar os dados. Verifique os campos e tente novamente.",
        type: "error",
        show: true,
      });
    }
  };

  const handleAddMedia = async (file) => {
    const token = localStorage.getItem("authToken");

    if (!file || !token) {
      setToast({
        message: "Por favor, selecione um arquivo válido.",
        type: "warning",
        show: true,
      });
      setShowError(true);
      return;
    }

    try {
      const fileType = file.type;
      const mediaType = fileType === "video/mp4" ? "video" : "image";
      const formData = new FormData();
      formData.append("EntityId", loggedUser.id);
      formData.append("EntityType", "user-media");
      formData.append("MediaType", mediaType);
      formData.append("File", file);

      await UploadMedia(formData, token);

      setIsMediaModalOpen(false);

      const updatedMediaList = await GetSpecificUserMedia(loggedUser.id, token);
      const updatedUrls = await GetUrlsFromMediaList(updatedMediaList, token);
      setMediaUrls(updatedUrls);
    } catch (err) {
      setToast({
        message: "Erro ao adicionar mídia. Tente novamente.",
        type: "error",
        show: true,
      });
      setShowError(true);
    }
  };

  const handleAddProfilePic = async (file) => {
    const token = localStorage.getItem("authToken");
    try {
      await UploadOrUpdateUserProfilePic(loggedUser.id, file, token);
      window.location.reload(); // Ou atualiza a imagem com estado se preferires
    } catch (err) {
      setToast({
        message: "Erro ao enviar imagem de perfil.",
        type: "error",
        show: true,
      });
    } finally {
      setIsProfilePicModalOpen(false);
    }
  };

  const fetchUserServices = useCallback(async () => {
    const token = localStorage.getItem("authToken");
    try {
      const response = await api.get("/Service", {
        headers: { Authorization: token },
      });
      const services = response.data.filter((s) => s.owner === parseInt(id));
      setUserServices(services);
    } catch (err) {
      setToast({
        message: "Erro ao carregar serviços. Tente novamente.",
        type: "error",
        show: true,
      });
    }
  }, [id]);

  const handleAddService = async (serviceData) => {
    const token = localStorage.getItem("authToken");

    try {
      // 1. Cria o serviço
      await api.post(
        "/Service",
        {
          owner: loggedUser.id,
          price: Number(serviceData.price),
          description: serviceData.description,
        },
        {
          headers: { Authorization: token },
        }
      );

      // 2. Faz GET para obter o ID do último serviço criado
      const allServices = await api.get("/Service", {
        headers: { Authorization: token },
      });

      const userServices = allServices.data.filter(
        (s) => s.owner === loggedUser.id
      );
      const latestService = userServices.reduce(
        (max, s) => (s.id > max.id ? s : max),
        userServices[0]
      );
      const latestServiceId = latestService?.id;

      // 3. Envia imagem, se existir
      if (serviceData.image && latestServiceId) {
        const formData = new FormData();
        formData.append("EntityId", latestServiceId);
        formData.append("EntityType", "service");
        formData.append("MediaType", "image");
        formData.append("File", serviceData.image);

        await api.post("/Media/upload", formData, {
          headers: {
            Authorization: token,
            "Content-Type": "multipart/form-data",
          },
        });
      }

      setToast({
        message: "Serviço criado com sucesso!",
        type: "success",
        show: true,
      });
      setIsServiceModalOpen(false);

      setTimeout(() => {
        window.location.reload();
      }, 800);
    } catch (err) {
      console.error("Erro ao criar serviço:", err);
      setToast({
        message: "Erro ao criar serviço.",
        type: "error",
        show: true,
      });
    }
  };

  const handleAddSkill = async (skillData) => {
    const token = localStorage.getItem("authToken");

    if (!skillData || !token) {
      setToast({
        message: "Por favor, preencha todos os campos da skill.",
        type: "warning",
        show: true,
      });
      setShowError(true);
      return;
    }

    try {
      await AddUserSkill(
        {
          userId: loggedUser.id,
          ...skillData,
        },
        token
      );

      setIsSkillModalOpen(false);
      const updatedSkills = await GetUserSkills(loggedUser.id, token);
      console.log("Updated skills:", updatedSkills);
      console.log("User ID:", loggedUser.id);
      setUserSkills(updatedSkills);
    } catch (err) {
      setToast({
        message: "Erro ao adicionar skill. Tente novamente.",
        type: "error",
        show: true,
      });
      setShowError(true);
    }
  };

  const handleAddStudio = async (studioData) => {
    const token = localStorage.getItem("token");
    const loggedUser = JSON.parse(localStorage.getItem("userData"));

    try {
      // Criar o estúdio
      const payload = {
        type: studioData.tipo,
        priceCoverage: studioData.precoCoverage,
        locationId: userData.locationId,
        owner: loggedUser.id,
      };

      const response = await api.post("/Studio", payload, {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      });

      if (!response.data || !response.data.id) {
        throw new Error("Erro ao criar estúdio: ID não retornado.");
      }

      const updatedStudios = await GetUserStudios(loggedUser.id, token);
      setUserStudios(updatedStudios);

      const newStudioId = response.data.id;

      // Fazer upload da imagem se existir
      if (studioData.banner) {
        const formData = new FormData();
        formData.append("File", studioData.banner);
        formData.append("EntityId", newStudioId);
        formData.append("EntityType", "studio-banner");
        formData.append("MediaType", "image");

        await api.post("/Media/upload", formData, {
          headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "multipart/form-data",
          },
        });
      }

      // Fechar modal e redirecionar para o novo estúdio
      setIsStudioModalOpen(false);
      navigate(`/studio/${newStudioId}`);
    } catch (error) {
      console.error("Erro ao criar estúdio:", error);
      throw new Error("Erro ao criar estúdio. Tente novamente.");
    }
  };

  const handleAddEvent = async (eventData) => {
    const loggedUser = JSON.parse(localStorage.getItem("userData"));
    const token = localStorage.getItem("authToken");

    try {
      // 1. Cria o evento
      const eventPayload = {
        name: eventData.name,
        description: eventData.description,
        startDate: eventData.startDate,
        endDate: eventData.endDate,
        locationId: userData.locationId,
        bandLimit: eventData.bandLimit,
        type: eventData.type,
        owner: loggedUser.id,
      };

      console.log("Event payload:", eventPayload);

      const response = await api.post("/Event", eventPayload, {
        headers: { Authorization: `Bearer ${token}` },
      });
      console.log("Evento criado:", response.data);

      const newEventId = response.data.id;

      // 2. Envia imagem, se existir
      if (eventData.image && newEventId) {
        const formData = new FormData();
        formData.append("EntityId", newEventId);
        formData.append("EntityType", "event");
        formData.append("MediaType", "image");
        formData.append("File", eventData.image);

        console.log("Form data:", formData);

        await api.post("/Media/upload", formData, {
          headers: {
            Authorization: token,
            "Content-Type": "multipart/form-data",
          },
        });
      }

      setToast({
        message: "Evento criado com sucesso!",
        type: "success",
        show: true,
      });
      setIsEventModalOpen(false);

      const events = await GetUserEvents(id, token);
      setUserEvents(events);

      setTimeout(() => {
        navigate(`/event/${newEventId}`); // Redireciona para o novo evento
      }, 1000);
    } catch (error) {
      console.error("Erro ao criar evento:", error);
      setToast({
        message: "Erro ao criar evento. Tente novamente.",
        type: "error",
        show: true,
      });
    }
  };

  useEffect(() => {
    if (!isLoading && activeTab === "services") {
      fetchUserServices();
    }
  }, [isLoading, activeTab, fetchUserServices]);

  useEffect(() => {
    const fetchProfileData = async () => {
      const token = localStorage.getItem("authToken");
      const storedProfilePicId = localStorage.getItem("ProfilePicID");

      if (!id || !token) {
        setToast({
          message: "ID ou token de autenticação não encontrado.",
          type: "error",
          show: true,
        });
        setShowError(true);
        setTimeout(() => navigate("/login"), 3000);
        return;
      }
      try {
        if (loggedUser && String(loggedUser.id) === id) {
          setUserData(loggedUser);

          if (storedProfilePicId && storedProfilePicId !== "0") {
            const response = await api.get(`/Media/url`, {
              headers: { Authorization: token },
              params: { id: storedProfilePicId },
            });
            if (response.data?.url) setProfilePicUrl(response.data.url);
          }

          const userMediaList = await GetSpecificUserMedia(id, token);
          const urls = await GetUrlsFromMediaList(userMediaList, token);
          setMediaUrls(urls);

          // Fetch user skills
          const skills = await GetUserSkills(id, token);
          setUserSkills(skills);

          const studios = await GetUserStudios(id, token);
          setUserStudios(studios);

          // Busca a lista de media com tipo "studio-banner"
          const mediaList = await api.get(`/Media/list`, {
            headers: { Authorization: token },
            params: {
              entityId: id,
              entityType: "studio-banner",
            },
          });

          // Extrai os dados da resposta
          const studioMediaList = mediaList.data;

          // Verifica se há mídias, pega as URLs e define o primeiro banner
          if (studioMediaList.length > 0) {
            const urls = await GetUrlsFromMediaList(studioMediaList, token);
            const bannerUrl = urls[0]?.src || null;
            setStudioBanner(bannerUrl);
            console.log("Studio Banner URL:", bannerUrl);
          } else {
            setStudioBanner(null);
            console.log("Studio Banner URL: nenhum encontrado");
          }

          const events = await GetUserEvents(id, token);
          setUserEvents(events);
        } else {
          const fetchedUser = await GetSpecificUserInfo(id, token);
          setUserData(fetchedUser);

          const profilePicId = await GetSpecificUserProfile(id, token);
          if (profilePicId !== 0) {
            const response = await api.get(`/Media/url`, {
              headers: { Authorization: token },
              params: { id: profilePicId },
            });
            if (response.data?.url) setProfilePicUrl(response.data.url);
          }

          const userMediaList = await GetSpecificUserMedia(id, token);
          const urls = await GetUrlsFromMediaList(userMediaList, token);
          setMediaUrls(urls);

          // Fetch user skills
          const skills = await GetUserSkills(id, token);
          setUserSkills(skills);

          const studios = await GetUserStudios(id, token);
          setUserStudios(studios);

          const events = await GetUserEvents(id, token);
          setUserEvents(events);
        }
      } catch (err) {
        setShowError(true);
      } finally {
        setIsLoading(false);
      }
    };
    fetchProfileData();
  }, [id, navigate]);

  if (isLoading) {
    return (
      <div className="perfil-musico-page">
        <Menu handleEditProfile={handleEditProfileClick} />

        <div className="loading-container">
          <div className="spinner"></div>
          <div>A carregar perfil...</div>
        </div>
      </div>
    );
  }

  return (
    <div className="perfil-musico-page">
      <Menu handleEditProfile={handleEditProfileClick} />

      {toast.show && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast({ ...toast, show: false })}
        />
      )}

      <section className="perfil-tabs">
        <button
          className={`tab ${activeTab === "about" ? "active" : ""}`}
          onClick={() => handleTabClick("about")}
        >
          Sobre mim
        </button>
        <button
          className={`tab ${activeTab === "bands" ? "active" : ""}`}
          onClick={() => handleTabClick("bands")}
        >
          Bandas
        </button>
        <button
          className={`tab ${activeTab === "studios" ? "active" : ""}`}
          onClick={() => handleTabClick("studios")}
        >
          Estúdios
        </button>
        <div className="tab-spacer" />{" "}
        {/* Este é o espaço reservado á imagem */}
        <button
          className={`tab ${activeTab === "services" ? "active" : ""}`}
          onClick={() => handleTabClick("services")}
        >
          Serviços
        </button>
        <button
          className={`tab ${activeTab === "skills" ? "active" : ""}`}
          onClick={() => handleTabClick("skills")}
        >
          Skills
        </button>
        <button
          className={`tab ${activeTab === "events" ? "active" : ""}`}
          onClick={() => handleTabClick("events")}
        >
          Eventos Participados
        </button>
      </section>

      <div className="perfil-photo">
        <img
          className="placeholder-photo"
          src={profilePicUrl || pessoa}
          alt="Foto de perfil"
          onClick={() => {
            if (loggedUser && String(loggedUser.id) === id) {
              setIsProfilePicModalOpen(true);
            }
          }}
        />

        {loggedUser && String(loggedUser.id) === id && (
          <div className="photo-overlay">
            <Camera size={28} color="white" />
          </div>
        )}
      </div>

      <section className="perfil-info">
        <div className="user-main-info">
          <h2>
            {" "}
            {userData.age} Anos · {userData.name} {userData.surname} ·{" "}
            {userSkills.length > 0
              ? {
                  Música: "Músico",
                  Fotografia: "Fotógrafo",
                  Videografia: "Videógrafo",
                  Gestão: "Gestor",
                  "Engenharia de som": "Engenheiro de Som",
                }[userSkills[0].category] || "Músico"
              : "Músico"}{" "}
          </h2>
        </div>

        <p className="descricao">Olá Backstage, sou @ {userData.name} 👋</p>
        <p className="descricao-texto">
          {userData.description || "Descrição do músico não disponível."}
        </p>
      </section>

      {isEditProfile && (
        <section className="edit-profile">
          <h3>Editar Perfil:</h3>
          {/* Conteúdo do formulário de edição */}
          {fieldError.firstName && (
            <p className="field-error">{fieldError.firstName}</p>
          )}
          <TextInput
            placeholder="Nome"
            value={firstName}
            onChange={(e) => setFirstName(e.target.value)}
          />
          {fieldError.lastName && (
            <p className="field-error">{fieldError.lastName}</p>
          )}
          <TextInput
            placeholder="Sobrenome"
            value={lastName}
            onChange={(e) => setLastName(e.target.value)}
          />
          {fieldError.idade && (
            <p className="field-error">{fieldError.idade}</p>
          )}
          <TextInput
            placeholder="Idade"
            value={idade}
            onChange={(e) => setIdade(e.target.value)}
          />

          <TextInput
            placeholder="Descrição"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />

          <div className="dropdown-wrapper">
            <div className="dropdown-header" onClick={toggleDropdown}>
              {motivation ? motivation.label : "Música"}
              <span className="dropdown-arrow">▾</span>
            </div>
            {isOpen && (
              <div className="dropdown-list">
                {motivationOptions.map((option, index) => (
                  <div
                    key={index}
                    className="dropdown-item"
                    onClick={() => handleSelect(option)}
                  >
                    <span>{option.label}</span>
                    {option.icon && (
                      <span className="emoji-icon">{option.icon}</span>
                    )}
                  </div>
                ))}
              </div>
            )}
          </div>

          <button className="button" onClick={EditData}>
            Atualizar
          </button>
        </section>
      )}

      {/* Seção About Me */}
      {!isEditProfile && activeTab === "about" && (
        <section className="perfil-galeria tab-about">
          <div className="galeria-header">
            <h3>
              Vídeos e fotos do {userData.name} {userData.surname}:
            </h3>

            {loggedUser && String(loggedUser.id) === id && (
              <button
                className="add-button"
                onClick={() => setIsMediaModalOpen(true)}
              >
                <Plus size={24} />
              </button>
            )}
          </div>

          {mediaUrls.length === 0 ? (
            <p className="no-media-message">
              Este Utilizador não tem vídeos nem imagens disponíveis
            </p>
          ) : (
            <LazyGallery mediaItems={mediaUrls} />
          )}
        </section>
      )}

      {/* Seção Skills */}
      {!isEditProfile && activeTab === "skills" && (
        <section className="perfil-skills tab-skills">
          <div className="galeria-header">
            <h3>
              Skills de {userData.name} {userData.surname}:
            </h3>

            {loggedUser && String(loggedUser.id) === id && (
              <button
                className="add-button"
                onClick={() => setIsSkillModalOpen(true)}
              >
                <Plus size={24} />
              </button>
            )}
          </div>

          {userSkills.length === 0 ? (
            <p className="no-media-message">
              Este Utilizador não tem skills adicionadas
            </p>
          ) : (
            <SkillsGallery skills={userSkills} />
          )}
        </section>
      )}

      {/* Seções vazias para os outros tabs */}
      {!isEditProfile && activeTab === "bands" && (
        <section className="perfil-skills tab-bands">
          <UserBand userId={id} />
        </section>
      )}

      {!isEditProfile && activeTab === "studios" && (
        <section className="perfil-skills tab-studios">
          <div className="galeria-header">
            <h3>
              Estúdios de {userData.name} {userData.surname}:
            </h3>
            {loggedUser && (
              <button
                className="add-button"
                onClick={() => setIsStudioModalOpen(true)}
              >
                <Plus size={24} />
              </button>
            )}
          </div>
          {userStudios.length === 0 ? (
            <p className="no-media-message">
              Este Utilizador não tem estúdios adicionados
            </p>
          ) : (
            <div className="skills-gallery">
              {userStudios.map((studio) => (
                <div
                  key={studio.id}
                  className="studio-card"
                  onClick={() => navigate(`/studio/${studio.id}`)}
                >
                  <StudioImage studio={studio} />
                  <h4>{studio.type}</h4>
                  <p>Preço: {studio.priceCoverage}€</p>
                </div>
              ))}
            </div>
          )}
        </section>
      )}


      {!isEditProfile && activeTab === "services" && (
        <section className="perfil-skills tab-services">
          <div className="galeria-header">
            <h3>
              Serviços oferecidos por {userData.name} {userData.surname}:
            </h3>
            {loggedUser && String(loggedUser.id) === id && (
              <button
                className="add-button"
                onClick={() => setIsServiceModalOpen(true)}
              >
                <Plus size={24} />
              </button>
            )}
          </div>

          {userServices.length === 0 ? (
            <p className="no-media-message">
              Este utilizador não oferece serviços no momento
            </p>
          ) : (
            <div className="skills-gallery">
              {userServices.map((service) => (
                <ServiceCard key={service.id} service={service} />
              ))}
            </div>
          )}
        </section>
      )}

      {!isEditProfile && activeTab === "events" && (
        <section className="perfil-events tab-events">
          <div className="galeria-header">
            <h3>
              Eventos Participados por {userData.name} {userData.surname}:
            </h3>
            {loggedUser && String(loggedUser.id) === id && (
              <button
                className="add-button"
                onClick={() => setIsEventModalOpen((prev) => !prev)}
              >
                <Plus size={24} />
              </button>
            )}
          </div>

          {userEvents.length === 0 ? (
            <p className="no-media-message">
              Este Utilizador não está a hospedar Eventos no momento
            </p>
          ) : (
            <div className="event-grid">
              <EventsParticipant userId={id} />
            </div>
          )}
        </section>
      )}

      <AddMediaModal
        isOpen={isMediaModalOpen}
        onClose={() => setIsMediaModalOpen(false)}
        onAddMedia={handleAddMedia}
      />

      <AddProfilePicModal
        isOpen={isProfilePicModalOpen}
        onClose={() => setIsProfilePicModalOpen(false)}
        onAddProfilePic={handleAddProfilePic}
      />

      <AddSkillModal
        isOpen={isSkillModalOpen}
        onClose={() => setIsSkillModalOpen(false)}
        onAddSkill={handleAddSkill}
      />

      <AddServiceModal
        isOpen={isServiceModalOpen}
        onClose={() => setIsServiceModalOpen(false)}
        onAddService={handleAddService}
      />

      <AddStudioModal
        isOpen={isStudioModalOpen}
        onClose={() => setIsStudioModalOpen(false)}
        onAddStudio={handleAddStudio}
      />

      <AddEventModal
        isOpen={isEventModalOpen}
        onClose={() => setIsEventModalOpen(false)}
        onAddEvent={handleAddEvent}
      />
    </div>
  );
}

export default Profile;
