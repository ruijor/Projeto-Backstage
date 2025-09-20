import React, { useEffect, useState, useRef } from "react";
import { useParams } from "react-router-dom";
import Menu from "../components/TopMenu";
import pessoa from "../assets/pessoa.png";
import "../styles/Profile.css";
import "../styles/UserChatPage.css";
import api from "../utils/api";
import { SendHorizontal } from "lucide-react";
import {
  GetSpecificUserInfo,
  GetSpecificUserProfile,
  GetPrivateMessages,
  SendPrivateMessage
} from "../utils/services";
import ToastAlert from "../components/ToastAlert";

function UserChatPage() {
    const { id } = useParams();
    const [userData, setUserData] = useState(null);
    const [profilePicUrl, setProfilePicUrl] = useState("");
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");
    const [messages, setMessages] = useState([]);
    const [currentUserId, setCurrentUserId] = useState(null);
    const [newMessage, setNewMessage] = useState("");

    const [toast, setToast] = useState({ message: "", type: "error", show: false });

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
            await SendPrivateMessage(currentUserId, Number(id), newMessage, token);
            setNewMessage("");
            window.location.reload();
        } catch (err) {
            setToast({ message: "Erro ao enviar a mensagem. Tente novamente.", type: "error", show: true });
        }
    };

    useEffect(() => {
        const fetchUserData = async () => {
        const token = localStorage.getItem("authToken");
        const userDataStr = localStorage.getItem("userData");
        let loggedUserId = null;

        if (userDataStr) {
        const user = JSON.parse(userDataStr);
        loggedUserId = user.id;
        console.log("ID do usuário:", loggedUserId);
        }

        if (!id || !token || !loggedUserId) {
        setToast({ message: "ID, token ou utilizador logado ausente.", type: "error", show: true });
        return;
        }

        setCurrentUserId(Number(loggedUserId));

        try {
        const user = await GetSpecificUserInfo(id, token);
        setUserData(user);

        const profilePicId = await GetSpecificUserProfile(id, token);
        if (profilePicId !== 0) {
            const res = await api.get(`/Media/url`, {
            headers: { Authorization: token },
            params: { id: profilePicId },
            });
            if (res.data?.url) setProfilePicUrl(res.data.url);
        }

        const msgs = await GetPrivateMessages(loggedUserId, id);
        const sorted = msgs.sort((a, b) => new Date(a.timestamp) - new Date(b.timestamp));
        setMessages(sorted);
        } catch (err) {
        setToast({ message: "Erro ao carregar dados. Tente novamente.", type: "error", show: true });
        } finally {
        setIsLoading(false);
        }
    };

    fetchUserData();
    }, [id]);


  if (isLoading) return <div className="loading-container">A carregar dados...</div>;
  if (error) return <div className="error-message">{error}</div>;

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
            <img
            className="placeholder-photo"
            src={profilePicUrl || pessoa}
            alt="Foto de perfil"
            />
        </div>

        <section className="perfil-info">
            <div className="user-main-info">
            <h2>{userData.age} Anos · {userData.name} {userData.surname}</h2>
            </div>
        </section>

        <section className="chat-section" ref={chatSectionRef}>
            {messages.map((msg) => {
            const isSender = msg.userId === currentUserId;
            return (
                <div
                key={msg.id}
                className={`chat-message ${isSender ? "sent" : "received"}`}
                >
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

export default UserChatPage;
