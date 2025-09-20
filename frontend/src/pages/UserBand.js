import React, { useState, useEffect } from "react";
import api from "../utils/api";
import "../styles/BandProfile.css";
import { LucideBadgeInfo, Plus } from "lucide-react";
import { useLocation } from "react-router-dom";
import AddBandModal from "../components/AddBandModal";
import "../styles/UserBand.css";
import {
  GetSpecificUserInfo,
  GetSpecificUserProfile,
  GetBandProfileImage,
  GetUrlsFromMediaList,
  GetSpecificBandMembers,
  GetSpecificUserBand,
  GetSpecificBandInfo,
} from "../utils/services";
import ToastAlert from "../components/ToastAlert";

function UserBand({ userId }) {
  const [loading, setLoading] = useState(true);
  const [userData, setUserData] = useState(null);
  const [userImageUrl, setUserImageUrl] = useState("/default-band.png");
  const [error, setError] = useState("");
  const [showError, setShowError] = useState(false);
  const [mediaUrls, setMediaUrls] = useState([]);
  const [isOwnProfile, setIsOwnProfile] = useState(false);
  const [allBandData, setAllBandData] = useState([]);
  const [isBandModalOpen, setIsBandModalOpen] = useState(false);

  const [toast, setToast] = useState({
    message: "",
    type: "error",
    show: false,
  });

  const loggedUser = JSON.parse(localStorage.getItem("userData"));

  const fetchUserData = async () => {
    try {
      const token = localStorage.getItem("authToken");

      if (!userId || !token) {
        setToast({
          message: "ID do utilizador ou token de autenticação não encontrado.",
          type: "error",
          show: true,
        });
        return;
      }

      // Buscar imagem do utilizador
      const userProfileResponse = await GetSpecificUserProfile(userId, token);
      if (userProfileResponse.data?.url) {
        setUserImageUrl(userProfileResponse.data.url);
      }

      // Buscar dados do utilizador
      const userInfoResponse = await GetSpecificUserInfo(userId, token);
      setUserData(userInfoResponse.data);

      // Buscar bandas
      const bandResponse = await GetSpecificUserBand(userId, token);

      if (bandResponse && bandResponse.length > 0) {
        const allBandDetails = [];

        for (const band of bandResponse) {
          const bandInfo = await GetSpecificBandInfo(band.bandId, token);

          const bandMembersResponse = await GetSpecificBandMembers(
            band.bandId,
            token
          );

          const bandMembers = bandMembersResponse || [];

          // Buscar dados completos dos membros
          const memberDetails = await Promise.all(
            bandMembers.map(async (member) => {
              try {
                const userInfo = await GetSpecificUserInfo(
                  member.userId,
                  token
                );
                return {
                  ...userInfo.data,
                  available: true,
                };
              } catch (err) {
                setToast({
                  message: `Erro ao buscar info do utilizador ${member.userId}. Tente novamente.`,
                  type: "warning",
                  show: true,
                });
                return {
                  name: "Desconhecido",
                  available: false,
                };
              }
            })
          );

          // Obter imagem da banda
          const bandImageId = await GetBandProfileImage(band.bandId, token);
          let imageUrl = "/default-band.png";

          if (bandImageId) {
            try {
              const bandImageResponse = await api.get("/Media/url", {
                headers: { Authorization: `Bearer ${token}` },
                params: { id: bandImageId },
              });

              imageUrl = bandImageResponse?.data.url || imageUrl;
            } catch (imgErr) {
              setToast({
                message: `Erro ao buscar imagem da banda. Tente novamente.`,
                type: "warning",
                show: true,
              });
            }
          }

          allBandDetails.push({
            ...bandInfo.data,
            bandId: band.bandId,
            name: bandInfo.name,
            description: bandInfo.description,
            imageUrl,
            members: memberDetails,
          });
        }
debugger;
        setAllBandData(allBandDetails);

      } else {
        setToast({
          message: "Utilizador não pertence a nenhuma banda.",
          type: "info",
          show: true,
        });
      }
    } catch (error) {
      setToast({
        message: "Erro ao buscar dados do utilizador. Tente novamente.",
        type: "error",
        show: true,
      });
    } finally {
      setLoading(false);
    }
  };

  const handleAddBand = async (bandData) => {
    const token = localStorage.getItem("authToken");

    try {
      // Obter o próximo ID da banda
      const userBands = await GetSpecificUserBand(userId, token);
      let newBandId = 1;

      if (Array.isArray(userBands) && userBands.length > 0) {
        const maxBandId = userBands.reduce((max, band) => {
          return band.bandId > max ? band.bandId : max;
        }, 0);
        newBandId = maxBandId + 1;
      }
      debugger;
      // Criar a banda
      const payload = {
        id: newBandId,
        name: bandData.nome,
        description: bandData.descricao,
      };

      const response = await api.post("/Band", payload, {
        headers: {
          Authorization: `Bearer ${token}`,
        },
      });

      // Fazer upload da imagem se existir
      if (bandData.image) {
        const formData = new FormData();
        formData.append("File", bandData.image);
        formData.append("EntityId", newBandId);
        formData.append("EntityType", "band-profilepic");
        formData.append("MediaType", "image");

        await api.post("/Media/upload", formData, {
          headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "multipart/form-data",
          },
        });
      }

      // Fechar modal e atualizar dados
      setIsBandModalOpen(false);
      fetchUserData();
    } catch (error) {
      console.error("Erro ao criar banda:", error);
      throw new Error("Erro ao criar banda. Tente novamente.");
    }
  };

  useEffect(() => {
    fetchUserData();
  }, [userId]);

  let location = useLocation();
  useEffect(() => {
    const pathRegex = /^\/profile\/(\d+)$/;
    const match = location.pathname.match(pathRegex);
    if (match && loggedUser.id && parseInt(match[1]) === loggedUser.id) {
      setIsOwnProfile(true);
    } else {
      setIsOwnProfile(false);
    }
  }, [location.pathname, loggedUser.id]);

  return (
    <div>
      {toast.show && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast({ ...toast, show: false })}
        />
      )}
      <div className="userBand-header">
        <h3 className="userBand-h3">Bandas: </h3>
        {isOwnProfile && (
          <div className="userBand-add-band">
            <button
              className="userBand-add-button"
              onClick={() => setIsBandModalOpen(true)}
            >
              <Plus className="add-icon" color="white" />
            </button>
          </div>
        )}
      </div>

      {loading ? (
        <div className="userBand-loading">
          <div className="spinner" />
        </div>
      ) : (
        <div className="userBand-band-cards">
          {!allBandData || allBandData.length === 0 ? (
            <p className="no-media-message">
              Este Utilizador não está em nenhuma banda
            </p>
          ) : (
            allBandData.map((band, index) => (
              <div key={band.bandId || index} className="userBand-band-card">
                <div className="userBand-bandCard-image">
                  <img
                    src={band.imageUrl || "/default-band.png"}
                    alt="Band"
                    className="userBand-band-image"
                  />
                </div>
                <h1 className="userBand-band-title">
                  {band.name?.toUpperCase() || "SEM NOME"}
                </h1>
                <p className="userBand-band-description">
                  {band.description || "Sem descrição disponível."}
                </p>
                <div className="userBand-user-list">
                  {band.members &&
                    band.members.map((user, idx) => (
                      <div key={idx} className="userBand-user-item">
                        <div className="userBand-user-info">
                          <p className="userBand-user-name">{user.Name}</p>
                        </div>
                      </div>
                    ))}
                </div>
              </div>
            ))
          )}
        </div>
      )}

      <AddBandModal
        isOpen={isBandModalOpen}
        onClose={() => setIsBandModalOpen(false)}
        onAddBand={handleAddBand}
      />
    </div>
  );
}

export default UserBand;
