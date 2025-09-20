import React, { useState } from "react";
import Banner from "../components/Banner";
import TextInput from "../components/TextInput";
import ButtonForm from "../components/ButtonForm";
import "../styles/Register.css";
import { Eye, EyeOff } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { useRegister } from "../context/RegisterContext";
import { GetUserByUsername } from "../utils/services";

function Register() {
  const navigate = useNavigate();
  const { setUserData } = useRegister();

  const [username, setUsername] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [email, setEmail] = useState("");
  const [idade, setIdade] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");

  const [passwordVisible, setPasswordVisible] = useState(false);
  const [confirmPasswordVisible, setConfirmPasswordVisible] = useState(false);
  const [errors, setErrors] = useState({});

  const togglePasswordVisibility = () => {
    setPasswordVisible(!passwordVisible);
  };

  const toggleConfirmPasswordVisibility = () => {
    setConfirmPasswordVisible(!confirmPasswordVisible);
  };

  const handleNext = async () => {
    const newErrors = {};
  
    if (!username.trim()) newErrors.username = "O nome de utilizador é obrigatório.";
    if (!firstName.trim()) newErrors.firstName = "O nome é obrigatório.";
    if (!lastName.trim()) newErrors.lastName = "O sobrenome é obrigatório.";
    if (!email.trim()) newErrors.email = "O email é obrigatório.";
    if (!idade.trim()) newErrors.idade = "A idade é obrigatória.";
    if (!password.trim()) newErrors.password = "A palavra-passe é obrigatória.";
    if (!confirmPassword.trim()) newErrors.confirmPassword = "Confirme a palavra-passe.";
  
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (email && !emailRegex.test(email)) newErrors.email = "Email inválido.";

    const idadeRegex = /^\d*$/;
    if (isNaN(idade) || !idadeRegex.test(idade)) newErrors.idade = "Este campo só aceita numeros";

    if (idade < 16 || idade > 110) newErrors.idade = "Idade Inválida. Deve ter entre 16 e 110 anos";
  
    const passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{12,}$/;
    if (password && !passwordRegex.test(password)) {
      newErrors.password = "A palavra-passe deve ter pelo menos 12 caracteres, incluindo uma letra maiúscula, uma minúscula, um número e um caractere especial.";
    }
  
    if (password && confirmPassword && password !== confirmPassword) {
      newErrors.confirmPassword = "As palavras-passe não coincidem.";
    }
  
    // Verificação de username duplicado
    if (username.trim()) {
      const existingUser = await GetUserByUsername(username);
      if (existingUser) {
        newErrors.username = "O nome de utilizador já existe. Escolha outro.";
      }
    }
  
    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }
  
    setUserData((prev) => ({
      ...prev,
      username,
      firstName,
      lastName,
      email,
      password,
      idade: Number(idade),
    }));
  
    navigate("/registeraddress");
  };

  return (
    <div className="page-container">
      <Banner welcomeText="Bem vindos ao" />
      <div className="right-container">
        <div className="form-container">
          <h2 className="title-register">Dados Pessoais</h2>

          {errors.username && <p className="field-error">{errors.username}</p>}
          <TextInput placeholder="Username" value={username} onChange={(e) => setUsername(e.target.value)} />
          {errors.firstName && <p className="field-error">{errors.firstName}</p>}
          <TextInput placeholder="Nome" value={firstName} onChange={(e) => setFirstName(e.target.value)} />
          {errors.lastName && <p className="field-error">{errors.lastName}</p>}
          <TextInput placeholder="Sobrenome" value={lastName} onChange={(e) => setLastName(e.target.value)} />
          {errors.email && <p className="field-error">{errors.email}</p>}
          <TextInput placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
          {errors.idade && <p className="field-error">{errors.idade}</p>}
          <TextInput placeholder="Idade" value={idade} onChange={(e) => setIdade(e.target.value)} />

          {errors.password && <p className="field-error">{errors.password}</p>}
          <div className="input-group">
            <div className="password-input-container">
              <input
                type={passwordVisible ? "text" : "password"}
                placeholder="Palavra-passe"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
              />
              <button type="button" className="toggle-password" onClick={togglePasswordVisibility}>
                {passwordVisible ? <EyeOff /> : <Eye />}
              </button>
            </div>
          </div>

          {errors.confirmPassword && <p className="field-error">{errors.confirmPassword}</p>}
          <div className="input-group">
            <div className="password-input-container">
              <input
                type={confirmPasswordVisible ? "text" : "password"}
                placeholder="Confirmar Palavra-passe"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
              />
              <button type="button" className="toggle-password" onClick={toggleConfirmPasswordVisibility}>
                {confirmPasswordVisible ? <EyeOff /> : <Eye />}
              </button>
            </div>
          </div>

          <div className="register-section">
            <div className="btn-register">
              <ButtonForm btnName="Seguinte" onClick={handleNext} />
            </div>
            <p className="register-text">
              Já tem conta?{" "}
              <span className="register-link" onClick={() => navigate("/login")}>
                Entre aqui
              </span>
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Register;