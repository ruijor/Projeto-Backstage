import { BrowserRouter as Router, Routes, Route, useNavigate } from "react-router-dom";
import { useEffect } from "react";
import InitialPage from "./pages/InitialPage";
import Login from "./pages/Login";
import Register from "./pages/Register";
import RegisterAddress from "./pages/RegisterAddress";
import RegisterMotivation from "./pages/RegisterMotivation";
import RegisterSkills from "./pages/RegisterSkills";
import HomePage from "./pages/HomePage";
import BandProfile from "./pages/BandProfile";
import Profile from "./pages/Profile";
import EventDetailsAdmin from "./pages/EventDetailsAdmin";
import BandCreate from "./pages/BandCreate";
import UserChatPage from "./pages/UserChatPage";
import StudioPage from "./pages/StudioPage";
import BandChatPage from "./pages/BandChatPage";
import { isAuthenticated } from "./utils/auth"; // Importa a função de autenticação
import { RegisterProvider } from "./context/RegisterContext";

// Componente que verifica se o user já está autenticado e redireciona
function AuthRedirect() {
  const navigate = useNavigate();

  useEffect(() => {
    if (isAuthenticated()) {
      //navigate("/home");
    }
  }, [navigate]);

  return null;
}

function App() {
  return (
    <RegisterProvider>
      <Router>
        <AuthRedirect />
        <Routes>
          <Route path="/" element={<InitialPage />} />
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/registeraddress" element={<RegisterAddress />} />
          <Route path="/registermotivation" element={<RegisterMotivation />} />
          <Route path="/registerskills" element={<RegisterSkills />} />
          <Route path="/home" element={<HomePage />} />
          <Route path="/bandprofile/:id" element={<BandProfile />} />
          <Route path="/profile/:id" element={<Profile />} />
          <Route path="/event/:eventId" element={<EventDetailsAdmin />} />
          <Route path="/bandcreate" element={<BandCreate />} />
          <Route path="/chat/user/:id" element={<UserChatPage />} />
          <Route path="/studio/:studioId" element={<StudioPage />} />
          <Route path="/chat/band/:bandId" element={<BandChatPage />} />

        </Routes>
      </Router>
    </RegisterProvider>
  );
}

export default App;
