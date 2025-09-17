import React, { useState } from "react";
import { Link } from 'react-router-dom';
import "./Register.css";

function Register() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");

  const handleSubmit = (e) => {
    e.preventDefault();

    if (password !== confirmPassword) {
      alert("Passwords do not match!");
      return;
    }
    
    console.log({ email, password });
  };

  return (
    <div id="mainFormDiv">
      <h2>Register</h2>
      <form onSubmit={handleSubmit} id="mainForm">
        <div>
          <label>Email:</label><br />
          <input
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />
        </div>
        <div>
          <label>Password:</label><br />
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />
        </div>
        <div>
          <label>Confirm Password:</label><br />
          <input
            type="password"
            value={confirmPassword}
            onChange={(e) => setConfirmPassword(e.target.value)}
            required
          />
        </div>
        <button type="submit" style={{ marginTop: "10px" }}>Register</button>
      </form>
      <p  id="loginLinkP">
        Вже є аккаунт? <Link to="/login">Увійти</Link>
      </p>
    </div>
  );
}

export default Register;
