import React, { useState, useEffect } from "react";
import api from "../utils/api";
import "../styles/BandProfile.css";
import BandDescription from "./BandDescription";
import BandEvents from "./BandEvents";
import Menu from "../components/TopMenu";
import { useParams } from "react-router-dom";
import Modal from "@mui/material/Modal";
import AddVacancyModal from "./AddVacancyModal";
import ToastAlert from "../components/ToastAlert";

const instrumentIcons = {
  "violino": "🎻", "guitarra": "🎸", "viola": "🎸", "guitarra de jazz": "🎸",
  "guitarra acústica": "🎸", "violão": "🎸", "ukulele": "🪕",
  "cavaquinho": "🪕", "piano": "🎹", "teclado": "🎹",
  "bateria": "🥁", "baixo": "🎸",
  "flauta": "🎼", "saxofone": "🎷", "trompete": "🎺",
  "corneta": "🔏", "bombardino": "🎺", "acordeão": "🪗",
  "voz": "🎤", "música": "🎶", "fotografia": "📷",
  "videografia": "🎥", "gestão": "📊", "engenharia de som": "🎹"
};

const getInstrumentEmoji = (instrument, category) => {
  const instrumentKey = instrument?.toLowerCase?.() || "";
  const categoryKey = category?.toLowerCase?.() || "";
  return instrumentIcons[instrumentKey] || instrumentIcons[categoryKey] || "🎶";
};

function BandProfile() {
  const { id } = useParams();
  const bandId = parseInt(id);
  const [activeTab, setActiveTab] = useState("sobre");
  const [bandData, setBandData] = useState(null);
  const [members, setMembers] = useState([]);
  const [bandImageUrl, setBandImageUrl] = useState("/default-band.png");
  const [loading, setLoading] = useState(true);
  const [vacancies, setVacancies] = useState([]);
  const [selectedVacancy, setSelectedVacancy] = useState(null);
  const [userApplications, setUserApplications] = useState([]);
  const [candidates, setCandidates] = useState([]);
  const [isLoadingCandidates, setIsLoadingCandidates] = useState(false);
  const [isOwner, setIsOwner] = useState(false);
  const [isVacancyModalOpen, setIsVacancyModalOpen] = useState(false);
  const [toast, setToast] = useState({ message: "", type: "error", show: false });



  const loggedUser = JSON.parse(localStorage.getItem("userData"));

  const [isBandMember, setIsBandMember] = useState(false);

  useEffect(() => {
    const checkMembership = async () => {
      const token = localStorage.getItem("authToken");
      try {
        const res = await api.get("/BandMember", {
          headers: { Authorization: token },
        });

        const match = res.data.find(
          (m) => m.bandId === bandId && m.userId === loggedUser?.id
        );

        setIsBandMember(!!match);
      } catch (err) {
        console.error("Erro ao verificar membro da banda:", err);
      }
    };

    if (loggedUser) checkMembership();
  }, [bandId, loggedUser]);


  useEffect(() => {
    async function fetchBandData() {
      try {
        const token = localStorage.getItem("authToken");

        const bandResponse = await api.get(`/band/${bandId}`, {
          headers: { Authorization: `${token}` }
        });
        setBandData(bandResponse.data);

        const membersResponse = await api.get(`/BandMember/${bandId}`, {
          headers: { Authorization: `${token}` }
        });
        const memberIds = membersResponse.data;

        const userRequests = memberIds.map(async (member) => {
          const userResponse = await api.get(`/user/${member.userId}`, {
            headers: { Authorization: `${token}` }
          });

          const founder = member.founder;
          const user = userResponse.data;
          let profilePicUrl = "/default-user.png";

          try {
            const mediaList = await api.get("/Media/list", {
              params: {
                entityId: user.id,
                entityType: "user-profilepic"
              },
              headers: { Authorization: `${token}` }
            });

            if (mediaList.data.length > 0) {
              const mediaId = mediaList.data[0].id;

              const mediaUrlRes = await api.get("/Media/url", {
                params: { id: mediaId },
                headers: { Authorization: `${token}` }
              });

              if (mediaUrlRes.data?.url) {
                profilePicUrl = mediaUrlRes.data.url;
              }
            }
          } catch (err) {
            console.warn(`Sem imagem para o user ${user.id}`, err);
          }

          return {
            ...user,
            profilePicUrl,
            founder
          };
        });
        const users = await Promise.all(userRequests);
        setMembers(users);

        const mediaListResponse = await api.get(`/Media/list`, {
          params: {
            entityId: bandId,
            entityType: "band-profilepic"
          },
          headers: { Authorization: `${token}` }
        });

        if (mediaListResponse.data.length > 0) {
          const mediaId = mediaListResponse.data[0].id;

          const mediaUrlResponse = await api.get(`/Media/url`, {
            params: { id: mediaId },
            headers: { Authorization: `${token}` }
          });

          if (mediaUrlResponse.data?.url) {
            setBandImageUrl(mediaUrlResponse.data.url);
          }
        } else {
          setBandImageUrl("/default-band.png");
        }

        const galleryList = await api.get(`/Media/list`, {
          params: {
            entityId: bandId,
            entityType: "band-gallery"
          },
          headers: { Authorization: `${token}` }
        });

        const imageUrls = await Promise.all(
          galleryList.data.map(async (media) => {
            const urlResponse = await api.get(`/Media/url`, {
              params: { id: media.id },
              headers: { Authorization: `${token}` }
            });
            return urlResponse.data;
          })
        );

        setBandData(prev => ({
          ...prev,
          galleryImages: imageUrls
        }));

        const vacanciesResponse = await api.get(`/BandVacancy/band/${bandId}`, {
          headers: { Authorization: `${token}` }
        });
        setVacancies(vacanciesResponse.data);
      } catch (error) {
        console.error("Erro ao buscar dados:", error);
        setBandImageUrl("/default-band.png");
      } finally {
        setLoading(false);
      }
    }

    fetchBandData();
  }, [bandId]);

  useEffect(() => {
    const fetchUserApplications = async () => {
      const token = localStorage.getItem("authToken");
      try {
        const res = await api.get(`/VacancyCandidate`, {
          headers: { Authorization: `Bearer ${token}` },
        });
        const filtered = res.data.filter(vc => vc.user?.id === loggedUser?.id);
        setUserApplications(filtered);
      } catch (err) {
        console.error("Erro ao obter candidaturas do utilizador:", err);
      }
    };
    fetchUserApplications();

    const checkIfOwner = async () => {
      const token = localStorage.getItem("authToken");
      try {
        const res = await api.get("/BandMember", {
          headers: { Authorization: token }
        });

        const match = res.data.find(m => m.bandId === bandId && m.userId === loggedUser.id);
        setIsOwner(match?.founder === true);
      } catch (err) {
        console.error("Erro ao verificar proprietário da banda:", err);
      }
    };

    if (loggedUser) checkIfOwner();
  }, [loggedUser]);

  const fetchCandidates = async () => {
    const token = localStorage.getItem("authToken");
    if (!selectedVacancy) return;

    try {
      const res = await api.get(`/VacancyCandidate`, {
        headers: { Authorization: `Bearer ${token}` },
      });

      const filtered = res.data.filter(vc => vc.vacancyId === selectedVacancy.id);
      console.log(selectedVacancy.id);
      console.log(vc => vc.vacancyId);
      const detailedCandidates = await Promise.all(
        filtered.map(async (vc) => {
          try {
            const userRes = await api.get(`/user/${vc.userId}`, {
              headers: { Authorization: `Bearer ${token}` }
            });

            const user = userRes.data;

            // Tenta buscar a imagem do utilizador
            let profilePic = "/default-user.png";
            try {
              const mediaList = await api.get("/Media/list", {
                params: {
                  entityId: user.id,
                  entityType: "user-profilepic"
                },
                headers: { Authorization: `Bearer ${token}` }
              });

              if (mediaList.data.length > 0) {
                const mediaId = mediaList.data[0].id;
                const mediaUrlRes = await api.get("/Media/url", {
                  params: { id: mediaId },
                  headers: { Authorization: `Bearer ${token}` }
                });

                if (mediaUrlRes.data?.url) {
                  profilePic = mediaUrlRes.data.url;
                }
              }
            } catch (err) {
              console.warn("Sem imagem para user", user.id);
            }

            return {
              ...vc,
              user,
              profilePic
            };
          } catch (err) {
            console.error("Erro ao carregar dados do utilizador:", err);
            return null;
          }
        })
      );

      // Remove nulls
      const validCandidates = detailedCandidates.filter(c => c !== null);
      setCandidates(validCandidates);
    } catch (err) {
      console.error("Erro ao carregar candidatos:", err);
    } finally {
      setIsLoadingCandidates(false);
    }
  };

  useEffect(() => {
    if (isOwner && selectedVacancy) {
      fetchCandidates();
    }
  }, [selectedVacancy, isOwner]);


  const handleAcceptCandidate = async (candidato) => {
    const token = localStorage.getItem("authToken");
    try {
      // 1. Aprovar o candidato
      await api.put(`/VacancyCandidate`, {
        vacancyId: selectedVacancy.id,
        userId: candidato.user.id,
        approved: true
      }, {
        headers: { Authorization: `Bearer ${token}` }
      });

      // 2. Adicionar à banda (se ainda não for membro)
      const res = await api.get(`/BandMember/${bandId}`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      const alreadyMember = res.data.some(m => m.userId === candidato.user.id);

      if (!alreadyMember) {
        await api.post(`/BandMember`, {
          bandId,
          userId: candidato.user.id,
          founder: false
        }, {
          headers: { Authorization: `Bearer ${token}` }
        });
      }

      // 3. Eliminar todos os candidatos dessa vaga
      const allCandidatesRes = await api.get(`/VacancyCandidate`, {
        headers: { Authorization: `Bearer ${token}` }
      });

      const toDelete = allCandidatesRes.data.filter(vc => vc.vacancyId === selectedVacancy.id);
      for (const vc of toDelete) {
        await api.delete(`/VacancyCandidate/${vc.vacancyId}/${vc.userId}`, {
          headers: { Authorization: `Bearer ${token}` }
        });
      }

      // 4. Agora apagar a vaga
      await api.delete(`/BandVacancy/${selectedVacancy.id}`, {
        headers: { Authorization: `Bearer ${token}` }
      });

      window.location.reload();
    } catch (err) {
      console.error("Erro ao aceitar candidato e limpar vaga:", err);
    }
  };



  const handleCreateVacancy = async (form) => {
    const token = localStorage.getItem("authToken");
    try {
      await api.post("/BandVacancy", {
        ...form,
        bandId: bandId,
        experience: Number(form.experience),
      }, {
        headers: { Authorization: `Bearer ${token}` }
      });
      setToast({
        message: "Vaga criada com sucesso!",
        type: "success",
        show: true,
      });
      window.location.reload();
    } catch (err) {
      setToast({
        message: "Erro ao criar vaga",
        type: "Error",
        show: true,
      });
    }
  };


  const handleApply = async (vacancyId, vacancyInstrument, vacancyExperience) => {
    try {
      const token = localStorage.getItem("authToken");

      // 1. Obter skills do user
      const skillRes = await api.get(`/Skill/user/${loggedUser.id}`, {
        headers: { Authorization: `Bearer ${token}` }
      });

      const userSkills = skillRes.data || [];

      // 2. Verificar se o user tem a skill necessária
      const isQualified = userSkills.some(
        (skill) =>
          skill.instrument === vacancyInstrument &&
          skill.experience >= vacancyExperience
      );

      if (!isQualified) {
        setToast({
          message: "Não tem os requisitos necessários para esta vaga.",
          type: "Error",
          show: true,
        });
        return;
      }

      // 3. Se qualificado, prossegue com candidatura
      await api.post(`/VacancyCandidate`, {
        vacancyId,
        userId: loggedUser.id,
        approved: false,
      }, {
        headers: { Authorization: `Bearer ${token}` },
      });

      setToast({
        message: "Candidatura enviada com sucesso!",
        type: "success",
        show: true,
      });

      setSelectedVacancy(null);

    } catch (err) {
      setToast({
        message: "Erro ao candidatar-se: " + (err.response?.data?.message || "Erro desconhecido"),
        type: "Error",
        show: true,
      });
    }
  };


  if (loading) return (
    <div className="perfil-musico-page">
      <div className="loading-container">
        <div className="spinner"></div>
        <div>A carregar banda...</div>
      </div>
    </div>
  );
  if (!bandData) return <div>Erro ao carregar perfil da banda.</div>;

  return (
    <div>
      <Menu isBandMember={isBandMember} bandId={bandId} />
      {toast.show && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast({ ...toast, show: false })}
        />
      )}

      <div className="band-profile-container">
        <div className="band-profile-navbar">
          <button className={activeTab === "sobre" ? "active" : ""} onClick={() => setActiveTab("sobre")}>
            Sobre a banda
          </button>

          <div className="band-profile-image-container">
            <img src={bandImageUrl} alt="Banda" className="band-profile-image" />
          </div>

          <button className={activeTab === "eventos" ? "active" : ""} onClick={() => setActiveTab("eventos")}>
            Eventos Participados
          </button>
        </div>

        <div className="band-profile-content">
          {activeTab === "sobre" ? (
            <>
              <BandDescription
                bandData={bandData}
                members={members}
                vacancies={vacancies}
                onVacancyClick={(vaga) => {
                  setSelectedVacancy(vaga);
                  if (isOwner) fetchCandidates();
                }}
                getInstrumentEmoji={getInstrumentEmoji}
                isOwner={isOwner}
                onOpenVacancyModal={() => setIsVacancyModalOpen(true)}
                isBandMember={isBandMember}
              />

            </>
          ) : (
            <BandEvents bandId={bandId} />
          )}
        </div>
      </div>

      <AddVacancyModal
        isOpen={isVacancyModalOpen}
        onClose={() => setIsVacancyModalOpen(false)}
        onSubmit={handleCreateVacancy}
      />

      <Modal open={!!selectedVacancy} onClose={() => setSelectedVacancy(null)}>
        <div className="modal-container modal">
          {selectedVacancy && (
            <>
              <div className="header">
                <div className="icon">
                  {getInstrumentEmoji(selectedVacancy.instrument, selectedVacancy.category)}
                </div>
                <h3 className="category">
                  Vaga para {selectedVacancy.instrument} <br />
                  <span style={{ fontSize: "1rem" }}>{selectedVacancy.experience} Anos de experiência</span>
                </h3>
              </div>

              {isOwner ? (
                <>
                  {isLoadingCandidates ? (
                    <p>A carregar candidatos...</p>
                  ) : candidates.length === 0 ? (
                    <p style={{ textAlign: "center" }}>Nenhuma candidatura recebida.</p>
                  ) : (
                    <div className="candidates-list">
                      {candidates.map((candidato) => (
                        <div className="candidate-box" key={candidato.id}>
                          <img
                            src={candidato.profilePic || "/default-user.png"}
                            alt={`${candidato.user.name} ${candidato.user.surname}`}
                            className="candidate-img"
                          />
                          <div className="candidate-info">
                            <strong>
                              {candidato.user.name} {candidato.user.surname}
                            </strong>{" "}
                            • {candidato.user.age} Anos
                          </div>
                          <div className="candidate-actions">
                            <button
                              className="info-button"
                              title="Ver Perfil"
                              onClick={() => window.open(`/profile/${candidato.user.id}`, "_blank")}
                            >
                              ℹ️
                            </button>
                            <button
                              className="reject-button"
                              title="Rejeitar"
                              onClick={async () => {
                                const token = localStorage.getItem("authToken");
                                await api.delete(`/VacancyCandidate/${selectedVacancy.id}/${candidato.user.id}`, {
                                  headers: { Authorization: `Bearer ${token}` },
                                });
                                window.location.reload();
                              }}
                            >
                              ❌
                            </button>
                            <button
                              className="accept-button"
                              title="Aceitar"
                              onClick={() => handleAcceptCandidate(candidato)}
                            >
                              ✅
                            </button>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </>
              ) : loggedUser ? (
                (() => {
                  const alreadyApplied = userApplications.some(
                    (a) => a.vacancyId === selectedVacancy.id
                  );

                  if (alreadyApplied) {
                    return <p>Já se candidatou a esta vaga.</p>;
                  }

                  return (
                    <div className="modal-buttons">
                      <button
                        className="apply-button"
                        onClick={() => handleApply(
                          selectedVacancy.id,
                          selectedVacancy.instrument,
                          selectedVacancy.experience
                        )}
                      >
                        Candidatar
                      </button>
                    </div>
                  );
                })()
              ) : (
                <p>Faça login para se candidatar a esta vaga.</p>
              )}
            </>
          )}
        </div>
      </Modal>

    </div>
  );
}

export default BandProfile;
