import { useEffect, useState } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import { FixedSizeList as List } from "react-window";
import { scroller } from "react-scroll";
import Menu from "../components/Menu";
import EventCard from "../components/EventCard";
import BandArtistCard from "../components/BandArtistCard";
import StudioCard from "../components/StudioCard";
import PieChart from "../components/PieChart";
import "../styles/HomePage.css";
import { isAuthenticated } from "../utils/auth";
import {
  GetLocationDetails,
  GetEventsByLocality,
  GetEventsByMunicipality,
  GetUsersByLocality,
  GetUsersByMunicipality,
  GetStudiosByLocality,
  GetStudiosByMunicipality,
  GetBandsByLocality,
  GetBandsByMunicipality,
  GetInstrumentCountByUsers,
} from "../utils/services";
import art from "../assets/backstageart.png";
import {  Mic, CalendarClock, UsersRound, Circle, Building, Search  } from "lucide-react";
import ToastAlert from "../components/ToastAlert";

function HomePage() {
  const navigate = useNavigate();

  const [searchTerm, setSearchTerm] = useState("");
  const [selectedFilter, setSelectedFilter] = useState("todos");
  const [showDropdown, setShowDropdown] = useState(false);

  const [toast, setToast] = useState({ message: "", type: "error", show: false });

  const [locationDetails, setLocationDetails] = useState(null);
  const [instrumentData, setInstrumentData] = useState([]);

  const [data, setData] = useState({
    events: [],
    artists: [],
    bands: [],
    studios: [],
  });

  const [loading, setLoading] = useState({
    events: true,
    artists: true,
    bands: true,
    studios: true,
  });

  const [municipalitySearch, setMunicipalitySearch] = useState({
    events: false,
    artists: false,
    bands: false,
    studios: false,
  });

  const [loadingMunicipality, setLoadingMunicipality] = useState({
    events: false,
    artists: false,
    bands: false,
    studios: false,
  });

  const authToken = localStorage.getItem("authToken");
  const userData = JSON.parse(localStorage.getItem("userData"));
  const locationId = userData?.locationId;

  const fetchDataByLocality = async (key, fetchFn) => {
    try {
      setLoading(prev => ({ ...prev, [key]: true }));
      const location = await GetLocationDetails(locationId, authToken);
      setLocationDetails(location);
      const result = await fetchFn(location.locality, authToken);
      setData(prev => ({ ...prev, [key]: result }));
    } catch (error) {
      console.error(`Erro ao recolher ${key}:`, error);
    } finally {
      setLoading(prev => ({ ...prev, [key]: false }));
    }
  };

  const fetchDataByMunicipality = async (key, fetchFn) => {
    try {
      setLoadingMunicipality(prev => ({ ...prev, [key]: true }));
      const location = await GetLocationDetails(locationId, authToken);
      const result = await fetchFn(location.municipality, authToken);
      setData(prev => ({ ...prev, [key]: result }));
      setMunicipalitySearch(prev => ({ ...prev, [key]: true }));
    } catch (error) {
      console.error(`Erro ao pesquisar ${key} por município:`, error);
    } finally {
      setLoadingMunicipality(prev => ({ ...prev, [key]: false }));
    }
  };

  const fetchInstrumentData = async () => {
    try {
      const location = await GetLocationDetails(locationId, authToken);
      const users = await GetUsersByLocality(location.locality, authToken);
      const counts = await GetInstrumentCountByUsers(users, authToken);
      setData(prev => ({ ...prev, artists: users }));
      setInstrumentData(counts);
    } catch (err) {
      setToast({ message: "Erro ao recolher artistas/instrumentos.", type: "error", show: true });
    } finally {
      setLoading(prev => ({ ...prev, artists: false }));
    }
  };

const normalize = (str) => {
  if (!str) return "";
  return str.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase().trim();
};

const searchMatches = (item) => {
  const term = normalize(searchTerm);
  if (!term) return true;

  const fields = [
    item.name,
    item.description,
    item.type,
    item.startDate,
    item.endDate,
    item.age?.toString(),
  ];

  return fields.some((field) => {
    if (!field) return false;
    return normalize(field.toString()).startsWith(term);
  });
};

const searchStudioMatches = (studio) => {
  const term = normalize(searchTerm);
  if (!term) return true;

  const normalizedName = normalize(studio.name || "");

 const fields = [
    studio.name,
    studio.type,
    studio.description,
    studio.price?.toString(),
    studio.priceCoverage?.toString(),
    studio.rating?.toString(),
    studio.num_rating?.toString(),
    `Estudio de ${studio.name}`,
  ];

  return fields.some((field) => {
    if (!field) return false;
    return normalize(field.toString()).startsWith(term);
  });
};


const sortData = (data, key) => {
  switch (key) {
    case 'events':
      return [...data].sort((a, b) => new Date(a.startDate) - new Date(b.startDate));
    case 'artists':
    case 'bands':
      return [...data].sort((a, b) => a.name.localeCompare(b.name));
    case 'studios':
      return [...data].sort((a, b) => (b.rating || 0) - (a.rating || 0));
    default:
      return data;
  }
};


const filteredData = {
  events: sortData(
    selectedFilter === "todos"
      ? data.events.filter(e => !searchTerm || searchMatches(e))
      : selectedFilter === "eventos"
        ? data.events.filter(e => !searchTerm || searchMatches(e))
        : data.events, 
    'events'
  ),
  artists: sortData(
    selectedFilter === "todos"
      ? data.artists.filter(a => !searchTerm || searchMatches(a))
      : selectedFilter === "artistas"
        ? data.artists.filter(a => !searchTerm || searchMatches(a))
        : data.artists,
    'artists'
  ),
  bands: sortData(
    selectedFilter === "todos"
      ? data.bands.filter(b => !searchTerm || searchMatches(b))
      : selectedFilter === "bandas"
        ? data.bands.filter(b => !searchTerm || searchMatches(b))
        : data.bands,
    'bands'
  ),
  studios: sortData(
    selectedFilter === "todos"
      ? data.studios.filter(s => !searchTerm || searchStudioMatches(s))
      : selectedFilter === "estudios"
        ? data.studios.filter(s => !searchTerm || searchStudioMatches(s))
        : data.studios,
    'studios'
  ),
};


  const handleFilterSelect = (filter) => {
  setSelectedFilter(filter);
  setShowDropdown(false);
};

const getFilterIcon = (type) => {
  switch (type) {
    case "eventos": return <CalendarClock size={18} />;
    case "artistas": return <Mic size={18} />;
    case "bandas": return <UsersRound size={18} />;
    case "estudios": return <Building size={18} />;
    default: return <Circle size={18} />;
  }
};

const getFilterLabel = (type) => {
  switch (type) {
    case "eventos": return "Eventos";
    case "artistas": return "Artistas";
    case "bandas": return "Bandas";
    case "estudios": return "Estúdios";
    default: return "Todos";
  }
};


  const fetchStudios = async () => {
    try {
      setLoading(prev => ({ ...prev, studios: true }));
      const location = await GetLocationDetails(locationId, authToken);
      const studios = await GetStudiosByLocality(location.locality, authToken);
        const combined = studios.map(studio => ({
          ...studio,
          entityType: "studio",
          name: studio.name || studio.type || "",
        }));
        setData(prev => ({ ...prev, studios: combined }));
      setData(prev => ({ ...prev, studios: combined }));
    } catch (error) {
      setToast({ message: "Erro ao recolher estúdios/serviços.", type: "error", show: true });
    } finally {
      setLoading(prev => ({ ...prev, studios: false }));
    }
  };

  useEffect(() => {
    if (!isAuthenticated()) {
      navigate("/");
      return;
    }

    const interval = setInterval(() => {
      if (!isAuthenticated()) navigate("/");
    }, 5 * 60 * 1000);

    if (authToken && locationId) {
      fetchDataByLocality("events", GetEventsByLocality);
      fetchInstrumentData();
      fetchDataByLocality("bands", GetBandsByLocality);
      fetchStudios();
    }

    return () => clearInterval(interval);
  }, [navigate]);

  const renderSection = (title, key, Component, itemHeight, getCard, selectedFilter) => {

    const filterMap = {
      events: "eventos",
      artists: "artistas",
      bands: "bandas",
      studios: "estudios",
  };

  const isHighlighted = selectedFilter === filterMap[key] || selectedFilter === "todos";
  
    return (
        <section id={key} className="home-section">
          <h2 className={`home-section-title ${isHighlighted ? "highlight-section" : ""}`}>
            {title}
          </h2>
          <div className="home-content">
            {loading[key] || loadingMunicipality[key] ? (
              <div className="sem-eventos">
                <div className="spinner-homepage" />
              </div>
            ) : data[key].length === 0 ? (
              <div className="sem-eventos">
                <h2>
                  {municipalitySearch[key]
                    ? `Infelizmente não existem ${key} no seu município.`
                    : `Não há ${key} na sua localidade, pretende pesquisar por município?`}
                </h2>
                {!municipalitySearch[key] && (
                  <button
                    className="home-button municipio-button"
                    onClick={() => {

                      const fetchMap = {
                        events: GetEventsByMunicipality,
                        artists: GetUsersByMunicipality,
                        bands: GetBandsByMunicipality,
                        studios: async (municipality, token) => {
                          const studios = await GetStudiosByMunicipality(municipality, token);
                          return studios.map(studio => ({
                            ...studio,
                            entityType: "studio",
                            name: studio.name || studio.type || "",
                          }));
                        }
                      };
                      fetchDataByMunicipality(key, fetchMap[key]);
                    }}
                    disabled={loadingMunicipality[key]}
                  >
                    Pesquisar por distrito
                  </button>
                )}
              </div>
            ) : (
              <div className="eventos-row">
                <List
                  height={itemHeight}
                  itemCount={filteredData[key].length}
                  itemSize={itemHeight < 300 ? 480 : 440}
                  layout="horizontal"
                  width={window.innerWidth}
                  className="eventos-list"
                >
                  {({ index, style }) => (
                    <div className="event-card-wrapper" style={style}>
                      {getCard(filteredData[key][index])}
                    </div>
                  )}
                </List>
              </div>
            )}
          </div>
        </section>
      );
    };

  return (
    <div>
      <Menu />

      {toast.show && (
      <ToastAlert
        message={toast.message}
        type={toast.type}
        onClose={() => setToast({ ...toast, show: false })}
      />
    )}


      {/* Início */}
      <section id="inicio" className="home-wallpaper">
        <div className="home-start-container">
          <div className="home-text-container">
            <h1 className="home-title">
              Em <span className="highlight-location">{locationDetails?.locality ?? "…"}</span> existe:
            </h1>
            <div className="home-subtitle-container">
              <p><span className="highlight-number">{data.events.length}</span> Evento{data.events.length !== 1 ? "s" : ""}</p>
              <p><span className="highlight-number">{data.artists.length}</span> Artista{data.artists.length !== 1 ? "s" : ""}</p>
              <p><span className="highlight-number">{data.bands.length}</span> Banda{data.bands.length !== 1 ? "s" : ""}</p>
            </div>
            <div className="home-subtitle-container">
              <p><span className="highlight-number">{data.studios.length}</span> Estudio{data.studios.length !== 1 ? "s" : ""}</p>
            </div>
          </div>
          <div className="home-chart-container">
            <h2 className="home-chart-title">Instrumentos mais populares em {locationDetails?.locality ?? "…"}</h2>
            <PieChart data={instrumentData} />
          </div>
        </div>
      </section>

      <div className="search-bar-container">
        <div className="filter-dropdown-select">
          <button className="filter-dropdown-toggle" onClick={() => setShowDropdown(!showDropdown)}>
            {getFilterIcon(selectedFilter)}
            <span>{getFilterLabel(selectedFilter)}</span>
          </button>
          {showDropdown && (
            <div className="filter-dropdown-menu">
              <div onClick={() => handleFilterSelect("todos")}>
                <Circle size={18} /> Todos
              </div>
              <div onClick={() => handleFilterSelect("eventos")}>
                <CalendarClock size={18} /> Eventos
              </div>
              <div onClick={() => handleFilterSelect("artistas")}>
                <Mic size={18} /> Artistas
              </div>
              <div onClick={() => handleFilterSelect("bandas")}>
                <UsersRound size={18} /> Bandas
              </div>
              <div onClick={() => handleFilterSelect("estudios")}>
                <Building size={18} /> Estúdios
              </div>
            </div>
          )}
        </div>

        <div className="search-wrapper">
          <input
            type="text"
            className="search-input"
            placeholder="Pesquisar..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
      </div>


      {/* Eventos */}
      {renderSection("Eventos perto de ti", "events", EventCard, 500, (item) => (
        <EventCard
          key={item.id}
          id={item.id}
          banner={item.image}
          name={item.name}
          type={item.type}
          startDate={item.startDate}
          endDate={item.endDate}
        />
      ), selectedFilter)}


      {/* Artistas */}
      {renderSection("Artistas perto de ti", "artists", BandArtistCard, 255, (artist) => {
        const shortDescription = artist.description?.split(" ").slice(0, 10).join(" ") + "...";
        return (
          <BandArtistCard
            key={artist.id}
            url={artist.image}
            h2={artist.name}
            h3={artist.age}
            p={shortDescription}
            id={artist.id}
            entity="artista"
          />
        );
      }, selectedFilter)}

      {/* Bandas */}
      {renderSection("Bandas perto de ti", "bands", BandArtistCard, 255, (band) => {
        const shortDescription = band.description?.split(" ").slice(0, 10).join(" ") + "...";
        return (
          <BandArtistCard
            key={band.id}
            url={band.image}
            h2={band.name}
            h3={""}
            p={shortDescription}
            id={band.id}
            entity="banda"
          />
        );
      }, selectedFilter)}

      {/* Estúdios */}
      {renderSection("Estúdios perto de ti", "studios", StudioCard, 500, (item) => (
        <StudioCard
          key={item.id}
          entityType={item.entityType}
          entityId={item.id}
          rating={parseFloat((item.rating || 0).toFixed(1))}
          num_rating={item.num_rating || 0}
          type={item.name}
          price={item.priceCoverage}
          description={item.description}
          imageUrl={item.banner}
        />
      ), selectedFilter)}

      {/* Sobre nós */}
      <section id="sobrenos" className="home-section">
        <h2 className="home-section-title">Sobre Nós</h2>
        <div className="sobre-nos-row">
          <div className="sobre-nos-texto">
            <p>
              Somos um grupo de cinco estudantes do curso de Licenciatura em Engenharia de Software e Informática (LESI):<br /><br />
              - <strong>Francisco Lemos</strong><br />
              - <strong>Rui Carvalho</strong><br />
              - <strong>João Gonçalves</strong><br />
              - <strong>João Albergaria</strong><br />
              - <strong>Joana Pimenta</strong>.
            </p>
            <p>
              Este projeto nasceu com a missão de juntar músicos locais e apaixonados pela arte para criar bandas e fomentar a cultura musical nos próprios bairros.
              Queremos transformar ruas, garagens ou salas de condomínio em verdadeiros palcos de expressão musical.
            </p>
          </div>
          <div className="sobre-nos-imagem">
            <img src={art} alt="Representação do projeto" />
          </div>
        </div>
      </section>
    </div>
  );
}

export default HomePage;
