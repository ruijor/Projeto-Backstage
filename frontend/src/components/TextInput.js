import React from "react";
import "../styles/TextInput.css";

function TextInput({ placeholder, value, onChange, type = "text" }) {
  return (
    <div className="input-group">
      <input
        type={type}
        placeholder={placeholder}
        value={value}
        onChange={onChange}
      />
    </div>
  );
}

export default TextInput;
