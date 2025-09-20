import React, { useState, useEffect } from "react";
import { LogOut, Menu as MenuIcon, X, Pencil, MessageSquare } from "lucide-react";
import "../styles/TopMenu.css";
import logo from '../assets/backstageIcon.png';
import pessoa from '../assets/pessoa.png';
import { Link as RouterLink, useNavigate, useLocation } from "react-router-dom";
import api from "../utils/api";
import { useParams } from "react-router-dom";


const Menu = ({ handleEditProfile }) => {

  const location = useLocation();


  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [profilePic, setProfilePic] = useState(pessoa); // Inicializa com a imagem padrão
  const [isLoading, setIsLoading] = useState(true);  // Controle de carregamento da imagem
  const [isOwnProfile, setIsOwnProfile] = useState(false);
  const isBandPage = location.pathname.startsWith("/band/");
  const [isBandMember, setIsBandMember] = useState(false);
  const [bandId, setBandId] = useState(null); // necessário para usar no botão de chat

  const navigate = useNavigate();

  const userData = localStorage.getItem("userData");
  const parsedUserData = userData ? JSON.parse(userData) : null;
  const userId = parsedUserData?.id;

  const pathRegex = /^\/profile\/(\d+)$/;
  const match = location.pathname.match(pathRegex);
  const profileId = match ? match[1] : null;


  const toggleSidebar = () => {
    setSidebarOpen(!sidebarOpen);
  };

  // Verifica se o Profile é do User logado
  useEffect(() => {
    const pathRegex = /^\/profile\/(\d+)$/;
    const match = location.pathname.match(pathRegex);
    if (match && userId && parseInt(match[1]) === userId) {
      setIsOwnProfile(true);
    } else {
      setIsOwnProfile(false);
    }
  }, [location.pathname, userId]);

  const handleLogout = () => {
    localStorage.removeItem("authToken");
    localStorage.removeItem("authTokenExpiresAt");
    navigate("/"); // redireciona para a inital page
  };

  const handleProfileClick = () => {
    if (userId) {
      navigate(`/profile/${userId}`);
    }
  };

  const fetchProfilePic = async () => {
    const token = localStorage.getItem("authToken");
    const profilePicID = localStorage.getItem("ProfilePicID") || 0;

    if (profilePicID !== "0") {
      try {
        const response = await api.get(`/Media/url`, {
          headers: { Authorization: `Bearer ${token}` },
          params: { id: profilePicID },
        });

        if (response.data && response.data.url) {
          setProfilePic(response.data.url);
        } else {
          setProfilePic(pessoa);
        }
      } catch (err) {
        console.error("Erro ao carregar a imagem de perfil:", err);
        setProfilePic(pessoa);
      }
    } else {
      setProfilePic(pessoa);
    }
    setIsLoading(false);
  };

  useEffect(() => {
    const checkBandMembership = async () => {
      const token = localStorage.getItem("authToken");
      const user = JSON.parse(localStorage.getItem("userData"));
      const match = location.pathname.match(/^\/bandprofile\/(\d+)$/);
      const extractedBandId = match ? parseInt(match[1], 10) : null;

      if (!token || !user || !extractedBandId) return;

      try {
        const res = await api.get(`/BandMember/${extractedBandId}`, {
          headers: { Authorization: token },
        });

        const isMember = res.data.some(
          (member) => Number(member.userId) === Number(user.id),
        );
        console.log(isMember);
        setIsBandMember(isMember);
        setBandId(extractedBandId);
      } catch (err) {
        console.error("Erro ao verificar se é membro da banda:", err);
      }
    };


    checkBandMembership();
  }, [location.pathname]);


  // Efeito para carregar a imagem do perfil quando o componente for montado
  useEffect(() => {
    fetchProfilePic();
  }, []);

  return (
    <>
      <nav className="topmenu-container">
        <RouterLink to="/home">
          <img src={logo} alt="Logo" className="topmenu-logo" />
        </RouterLink>

        <div className="topmenu-right">
          {isOwnProfile ? (
            <button className="topmenu-edit-button" onClick={handleEditProfile}>
              <Pencil size={24} />
            </button>
          ) : (
            <div className="topmenu-user-wrapper">
              <img
                src={isLoading ? pessoa : profilePic}
                alt="Pessoa"
                className="topmenu-user-image"
                onClick={handleProfileClick}
                style={{ cursor: "pointer" }}
              />
              {profileId && profileId !== String(userId) && (
                <button className="topmenu-message-button" onClick={() => navigate(`/chat/user/${profileId}`)}>
                  <MessageSquare size={24} />
                </button>
              )}
              {isBandMember && bandId && location.pathname.startsWith("/bandprofile/") && (
                <button
                  className="topmenu-message-button"
                  onClick={() => navigate(`/chat/band/${bandId}`)}
                >
                  <MessageSquare size={24} />
                </button>
              )}
            </div>
          )}
          <button className="topmenu-logout-button" onClick={handleLogout}>
            <LogOut size={24} />
          </button>
          <button className="topmenu-burger-button" onClick={toggleSidebar}>
            <MenuIcon size={24} />
          </button>
        </div>
      </nav>

      {/* Sidebar */}
      <div className={`sidebar ${sidebarOpen ? "open" : ""}`}>
        <button className="sidebar-close-button" onClick={toggleSidebar}>
          <X size={24} />
        </button>

        <ul className="sidebar-links">
        </ul>

        <div className="sidebar-bottom">
          {isOwnProfile ? (
            <button className="sidebar-logout-button" onClick={handleEditProfile}>
              <Pencil size={24} />
            </button>
          ) : (
            <>
              <img
                src={isLoading ? pessoa : profilePic}
                alt="Pessoa"
                className="sidebar-user-image"
                onClick={handleProfileClick}
                style={{ cursor: "pointer" }}
              />
              {profileId && profileId !== String(userId) && (
                <button className="topmenu-message-button" onClick={() => navigate(`/chat/user/${profileId}`)}>
                  <MessageSquare size={24} />
                </button>
              )}

            </>
          )}
          <button className="sidebar-logout-button" onClick={handleLogout}>
            <LogOut size={24} />
          </button>
        </div>
      </div>

      {/* Overlay */}
      {sidebarOpen && <div className="sidebar-overlay" onClick={toggleSidebar}></div>}
    </>
  );
};

export default Menu;
