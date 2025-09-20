import React, { useEffect, useState } from "react";
import api from "../utils/api";
import Menu from "../components/TopMenu";
import TextInput from "../components/TextInput";
import { GetBandProfileImage, GetUrlsFromMediaList } from "../utils/services";
import "../styles/BandCreate.css";
import ToastAlert from "../components/ToastAlert"; 

function BandCreate() {
  const [userImageUrl, setUserImageUrl] = useState("/default-band.png");
  const [bandId, setBandId] = useState(null);
  const [bandImageUrl, setBandImageUrl] = useState("/default-band.png");
  const [error, setError] = useState("");
  const [showError, setShowError] = useState(false);
  const [nome, setNome] = useState("");
  const [descricao, setDescricao] = useState("");
  const [mediaUrls, setMediaUrls] = useState([]);
  const [isMediaModalOpen, setIsMediaModalOpen] = useState(false);
  const loggedUser = JSON.parse(localStorage.getItem("userData"));
  const [toast, setToast] = useState({ message: "", type: "error", show: false });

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

      <div className="bandCreate-criar-banda">
          <h3 className="bandCreate-h3">Criar Banda</h3>

        <div className="bandCreate-image-container">
          <img
            className="bandCreate-band-image"
            src={bandImageUrl || "/default-band.png"}
            alt="Band Placeholder"
          />
          <button
            className="bandCreate-add-image-button"
            onClick={() => {
              const handleAddMedia = async (event) => {
                const token = localStorage.getItem("authToken");

                if (!file || !token) {
                  setError("Por favor, selecione um arquivo válido.");
                  setShowError(true);
                  return;
                }

                const file = event.target.files[0];
                if (!file) return;

                const formData = new FormData();
                formData.append("File", file);
                formData.append("EntityId", bandId);
                formData.append("EntityType", "band-profilepic");
                formData.append("MediaType", "image");

                setIsMediaModalOpen(false);

                const updatedMediaList = await GetBandProfileImage(
                  bandId,
                  token
                );
                const updatedUrls = await GetUrlsFromMediaList(
                  updatedMediaList,
                  token
                );
                setMediaUrls(updatedUrls);
                try {
                  const uploadResponse = await api.post(
                    "/Media/upload",
                    formData,
                    {
                      headers: {
                        Authorization: `Bearer ${token}`,
                        "Content-Type": "multipart/form-data",
                      },
                    }
                  );

                  if (uploadResponse.data?.url) {
                    setUserImageUrl(uploadResponse.data.url);
                  } else {
                    setToast({ message: "Falha ao obter a URL da imagem enviada.", type: "error", show: true });
                  }
                } catch (error) {
                  setToast({ message: "Erro ao enviar imagem. Tente novamente.", type: "error", show: true });
                }
              };

              const fileInput = document.createElement("input");
              fileInput.type = "file";
              fileInput.accept = "image/*";
              fileInput.onchange = handleAddMedia;
              fileInput.click();
            }}
          >
            Adicionar Imagem
          </button>
        </div>

        <div className="bandCreate-txtNomeBanda">
          <TextInput
            label="Nome da banda"
            placeholder="Digite o nome da banda"
            onChange={(e) => setNome(e.target.value)}
          />
        </div>

        <div className="bandCreate-txtDescricaoBanda">
          <TextInput
            label="Descrição"
            placeholder="Digite a descrição da banda"
            multiline
            rows={4}
            onChange={(e) => setDescricao(e.target.value)}
          />
        </div>

        <button
          className="bandCreate-criar-banda-btn"
          onClick={() => {
            const handleSubmit = async () => {
              try {
                const payload = {
                  name: nome,
                  description: descricao,
                };
                const response = await api.post("/Band", payload, {
                  headers: {
                    Authorization: `Bearer ${localStorage.getItem(
                      "authToken"
                    )}`,
                  },
                });

                if (response.data) {
                  setToast({ message: "Banda criada com sucesso!", type: "success", show: true });
                }
              } catch (error) {
                setToast({ message: "Erro ao criar banda. Tente novamente.", type: "error", show: true });
              }
            };

            handleSubmit();
          }}
        >
          Criar Banda
        </button>
      </div>
    </div>
  );
}

export default BandCreate;
