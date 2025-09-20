import React, { useState, useEffect } from "react";
import { LogOut, Menu as MenuIcon, X } from "lucide-react";
import "../styles/Menu.css";
import logo from '../assets/backstageIcon.png';
import pessoa from '../assets/pessoa.png';
import { Link } from "react-scroll";
import { useNavigate } from "react-router-dom";
import api from "../utils/api";

const Menu = () => {
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [profilePic, setProfilePic] = useState(pessoa); // Inicializa com a imagem padrão
  const [isLoading, setIsLoading] = useState(true);  // Controle de carregamento da imagem
  const navigate = useNavigate();

  const userData = localStorage.getItem("userData");
  const parsedUserData = userData ? JSON.parse(userData) : null;
  const userId = parsedUserData?.id;

  // Toggle da sidebar
  const toggleSidebar = () => {
    setSidebarOpen(!sidebarOpen);
  };

  // Função de logout
  const handleLogout = () => {
    localStorage.removeItem("authToken");
    localStorage.removeItem("authTokenExpiresAt");
    localStorage.removeItem("userData");
    localStorage.removeItem("ProfilePicID");
    navigate("/"); // Redireciona para a página inicial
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
  
  const handleProfileClick = () => {
    if (userId) {
      navigate(`/profile/${userId}`);
    }
  };

  // Carregar a imagem do perfil quando o componente for montado
  useEffect(() => {
    fetchProfilePic();
  }, []);

  return (
    <>
      <nav className="menu-container">
        <img src={logo} alt="Logo" className="menu-logo" />

        <ul className="menu-links">
          <li className="menu-link">
            <Link to="inicio" smooth={true} duration={500}>Início</Link>
          </li>
          <li className="menu-link">
            <Link to="events" smooth={true} duration={500}>Eventos</Link>
          </li>
          <li className="menu-link">
            <Link to="artists" smooth={true} duration={500}>Artistas</Link>
          </li>
          <li className="menu-link">
            <Link to="bands" smooth={true} duration={500}>Bandas</Link>
          </li>
          <li className="menu-link">
            <Link to="studios" smooth={true} duration={500}>Estudios</Link>
          </li>
          <li className="menu-link">
            <Link to="sobrenos" smooth={true} duration={500}>Sobre nós</Link>
          </li>
        </ul>

        <div className="menu-right">
          {isLoading ? (
            <img src={pessoa} alt="Pessoa" className="menu-user-image" onClick={handleProfileClick}/>
          ) : (
            <img src={profilePic} alt="Pessoa" className="menu-user-image" onClick={handleProfileClick}/>
          )}
          <button className="menu-logout-button" onClick={handleLogout}>
            <LogOut size={24} />
          </button>
          <button className="menu-burger-button" onClick={toggleSidebar}>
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
          <li className="sidebar-link">
            <Link to="inicio" smooth={true} duration={500}>Início</Link>
          </li>
          <li className="sidebar-link">
            <Link to="events" smooth={true} duration={500}>Eventos</Link>
          </li>
          <li className="sidebar-link">
            <Link to="artists" smooth={true} duration={500}>Artistas</Link>
          </li>
          <li className="sidebar-link">
            <Link to="bands" smooth={true} duration={500}>Bandas</Link>
          </li>
          <li className="sidebar-link">
            <Link to="studios" smooth={true} duration={500}>Estudios</Link>
          </li>
          <li className="sidebar-link">
            <Link to="sobrenos" smooth={true} duration={500}>Sobre nós</Link>
          </li>
        </ul>

        <div className="sidebar-bottom">
          {isLoading ? (
            <img src={pessoa} alt="Pessoa" className="sidebar-user-image"  onClick={handleProfileClick}/>
          ) : (
            <img src={profilePic} alt="Pessoa" className="sidebar-user-image"  onClick={handleProfileClick}/>
          )}
          <button className="sidebar-logout-button">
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