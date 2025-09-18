import React, { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import "./Login.css";

function Login() {
  const [email, setEmail] = useState(""); // для введення email
  const [password, setPassword] = useState(""); // для введення пароля
  const [loading, setLoading] = useState(false); // стан завантаження кнопки

  const nav = useNavigate(); // хук для навігації після логіну

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);

    try {
      // Відправляємо POST запит на сервер для логіну
      const res = await fetch("http://localhost:5158/api/auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
      });

      if (!res.ok) {
        alert("Email or password is incorrect!");
        setLoading(false);
        return;
      }

      const data = await res.json();
      // Зберігаємо дані користувача у localStorage
      localStorage.setItem("user", JSON.stringify({ ...data, isGuest: false }));
      localStorage.setItem("guest", "false"); // флаг, що це не гість
      nav("/mainpageurl"); // переходимо на головну сторінку
    } catch (err) {
      alert("Something went wrong. Please try again.");
      console.error(err);
      setLoading(false);
    }
  };

  const handleGuest = () => {
    // Створюємо тимчасового гостя без логіну
    const guestUser = {
      id: 0,
      email: "guest@example.com",
      isAdmin: false,
      isGuest: true,
      token: "guest-token" // для локального використання
    };
    localStorage.setItem("user", JSON.stringify(guestUser));
    localStorage.setItem("guest", "true");
    nav("/mainpageurl");
  };

  return (
    <div id="mainFormDivLogin">
      <h2>Login</h2>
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

        <button
          type="submit"
          className={loading ? "loading" : ""}
          style={{ marginTop: "10px" }}
          disabled={loading}
        >
          {loading ? "Processing..." : "Login"}
        </button>

        <button
          type="button"
          onClick={handleGuest}
          className="guest-btn"
        >
          Enter without an account
        </button>
      </form>

      <p id="loginLinkP">
        Don't have an account? <Link to="/register">Register</Link>
      </p>
    </div>
  );
}

export default Login;