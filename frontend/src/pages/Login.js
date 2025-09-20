import React, { useState } from "react";
import Banner from "../components/Banner";
import ButtonForm from "../components/ButtonForm";
import TextInput from "../components/TextInput";
import "../styles/Login.css";
import { Eye, EyeOff } from "lucide-react";
import { useNavigate } from "react-router-dom";
import ToastAlert from "../components/ToastAlert";
import { handleLogin } from "../utils/services";

function Login() {
  const navigate = useNavigate();
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [passwordVisible, setPasswordVisible] = useState(false);
  const [error, setError] = useState("");
  const [showError, setShowError] = useState(false);

  const togglePasswordVisibility = () => {
    setPasswordVisible(!passwordVisible);
  };
  
  return (
    <div className="page-container">
      <Banner welcomeText="Bem-vindo de volta ao" />
      <div className="right-container">
        <div className="form-container">

        {showError && (
          <ToastAlert
            message={error}
            type="error"
            onClose={() => setShowError(false)}
          />
        )}

          <TextInput
            placeholder="Username"
            value={username}
            onChange={(e) => setUsername(e.target.value)}
          />

          <div className="input-group">
            <div className="password-input-container">
              <input
                type={passwordVisible ? "text" : "password"}
                placeholder="Password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
              <button
                type="button"
                className="toggle-password"
                onClick={togglePasswordVisibility}
              >
                {passwordVisible ? <EyeOff /> : <Eye />}
              </button>
            </div>
          </div>

          <div className="login-section">
            <div className="btn-login">
              <ButtonForm btnName="Entrar" onClick={() => handleLogin(username, password, navigate, setError, setShowError)} />
            </div>
            <p className="register-text">
              És novo aqui?{" "}
              <span className="register-link" onClick={() => navigate("/register")}>
                Regista-te aqui
              </span>
            </p>
          </div>

        </div>
      </div>
    </div>
  );
}

export default Login;
