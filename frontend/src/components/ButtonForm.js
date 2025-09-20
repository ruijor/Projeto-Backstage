import React from "react";
import "../styles/ButtonForm.css";

function ButtonForm({ btnName, onClick }) {
  return (
    <button className="button" onClick={onClick}>
      {btnName}
    </button>
  );
}

export default ButtonForm;