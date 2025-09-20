import React, { useEffect, useState, useRef } from "react";
import { useParams } from "react-router-dom";
import Menu from "../components/TopMenu";
import pessoa from "../assets/pessoa.png";
import "../styles/Profile.css";
import "../styles/UserChatPage.css";
import api from "../utils/api";
import { SendHorizontal } from "lucide-react";
import ToastAlert from "../components/ToastAlert";

function BandChatPage() {
  const { bandId } = useParams();
  const [bandData, setBandData] = useState(null);
  const [messages, setMessages] = useState([]);
  const [newMessage, setNewMessage] = useState("");
  const [currentUserId, setCurrentUserId] = useState(null);
  const [toast, setToast] = useState({ message: "", type: "error", show: false });
  const [isLoading, setIsLoading] = useState(true);

  const chatSectionRef = useRef(null);

  useEffect(() => {
    const scrollToBottom = () => {
      if (chatSectionRef.current) {
        chatSectionRef.current.scrollTop = chatSectionRef.current.scrollHeight;
      }
    };
    scrollToBottom();
  }, [messages]);

  const handleSendMessage = async () => {
    if (!newMessage.trim()) return;

    const token = localStorage.getItem("authToken");

    try {
      await api.post(
        "/Message",
        {
          bandId: Number(bandId),
          userId: currentUserId,
          content: newMessage,
        },
        {
          headers: { Authorization: `Bearer ${token}` },
        }
      );

      setNewMessage("");
      fetchMessages(); // atualiza chat
    } catch (err) {
      setToast({ message: "Erro ao enviar mensagem.", type: "error", show: true });
    }
  };

  const fetchMessages = async () => {
    const token = localStorage.getItem("authToken");
    try {
      const res = await api.get(`/Message/band/${bandId}`, {
        headers: { Authorization: `Bearer ${token}` },
      });

      const sorted = res.data.sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp));
      setMessages(sorted);
    } catch (err) {
      setToast({ message: "Erro ao carregar mensagens.", type: "error", show: true });
    }
  };

  useEffect(() => {
    const token = localStorage.getItem("authToken");
    const user = localStorage.getItem("userData");

    if (user) {
      const parsed = JSON.parse(user);
      setCurrentUserId(parsed.id);
    }

    const fetchBand = async () => {
      try {
        const res = await api.get(`/band/${bandId}`, {
          headers: { Authorization: `Bearer ${token}` },
        });
        setBandData(res.data);
      } catch (err) {
        setToast({ message: "Erro ao carregar dados da banda.", type: "error", show: true });
      } finally {
        setIsLoading(false);
      }
    };

    fetchBand();
    fetchMessages();
  }, [bandId]);

  if (isLoading) return <div className="loading-container">A carregar...</div>;

  return (
    <div className="perfil-musico-page">
      <Menu />

      {toast.show && (
        <ToastAlert
          message={toast.message}
          type={toast.type}
          onClose={() => setToast({ ...toast, show: false })}
        />
      )}

      <section className="userchat-profilebanner" />

      <div className="perfil-photo">
        <img className="placeholder-photo" src={pessoa} alt="Foto da banda" />
      </div>

      <section className="perfil-info">
        <div className="user-main-info">
          <h2>{bandData?.name || "Banda"} 🎸</h2>
        </div>
      </section>

      <section className="chat-section" ref={chatSectionRef}>
        {messages.map((msg) => {
          const isSender = msg.userId === currentUserId;
          return (
            <div key={msg.id} className={`chat-message ${isSender ? "sent" : "received"}`}>
              <p>{msg.content}</p>
              <span className="timestamp">
                {new Date(msg.timestamp).toLocaleString("pt-PT")}
              </span>
            </div>
          );
        })}
      </section>

      <div className="message-input-container">
        <input
          type="text"
          value={newMessage}
          onChange={(e) => setNewMessage(e.target.value)}
          placeholder="Escreve uma mensagem..."
          className="message-input"
        />
        <button className="send-button" onClick={handleSendMessage}>
          <SendHorizontal color="#FFFFFF" size={20} />
        </button>
      </div>
    </div>
  );
}

export default BandChatPage;
