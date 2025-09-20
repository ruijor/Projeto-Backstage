import React, { useEffect } from "react";
import { X, Info } from "lucide-react";
import "../styles/ToastAlert.css";

const ToastAlert = ({ message, type = "error", onClose, duration = 4000 }) => {
  useEffect(() => {
    const timer = setTimeout(() => {
      onClose?.();
    }, duration);

    return () => clearTimeout(timer);
  }, [duration, onClose]);

  const colors = {
    error: {
      bg: "toast-bg-red",
      text: "toast-text-white",
      icon: <Info className="toast-icon" />,
    },
    success: {
      bg: "toast-bg-green",
      text: "toast-text-white",
      icon: <Info className="toast-icon" />,
    },
    warning: {
      bg: "toast-bg-yellow",
      text: "toast-text-black",
      icon: <Info className="toast-icon" />,
    },
  };

  const style = colors[type] || colors.error;

  return (
    <div className={`toast-container ${style.bg} ${style.text}`}>
      {style.icon}
      <p className="toast-message">{message}</p>
      <button onClick={onClose} className="toast-close-btn">
        <X className="toast-close-icon" />
      </button>
    </div>
  );
};

export default ToastAlert;
