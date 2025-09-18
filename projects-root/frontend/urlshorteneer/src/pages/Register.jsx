import React, { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import "./Register.css";

function Register() {
  const [email, setEmail] = useState(""); // email користувача
  const [password, setPassword] = useState(""); // пароль
  const [confirmPassword, setConfirmPassword] = useState(""); // підтвердження пароля
  const [loading, setLoading] = useState(false); // стан кнопки "Register"

  const nav = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (password !== confirmPassword) {
      alert("Passwords do not match!");
      return;
    }

    setLoading(true);

    try {
      // Відправка POST запиту на сервер для реєстрації
      const res = await fetch("http://localhost:5158/api/auth/register", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password, confirmPassword })
      });

      if (!res.ok) {
        const errorData = await res.json();
        alert(errorData.title || "User with this email already exists!");
        setLoading(false);
        return;
      }

      const data = await res.json();
      // Зберігаємо користувача у localStorage
      localStorage.setItem("user", JSON.stringify({ ...data, isGuest: false }));
      localStorage.setItem("guest", "false");
      nav("/mainpageurl"); // перенаправлення на головну
    } catch (err) {
      alert("Something went wrong. Please try again.");
      console.error(err);
      setLoading(false);
    }
  };

  const handleGuest = () => {
    // Створюємо тимчасового гостя
    const guestUser = {
      id: 0,
      email: "guest@example.com",
      isAdmin: false,
      isGuest: true,
      token: "guest-token"
    };
    localStorage.setItem("user", JSON.stringify(guestUser));
    localStorage.setItem("guest", "true");
    nav("/mainpageurl");
  };

  return (
    <div id="mainFormDiv">
      <h2>Registration</h2>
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

        <button
          type="submit"
          className={loading ? "loading" : ""}
          style={{ marginTop: "10px" }}
          disabled={loading}
        >
          {loading ? "Processing..." : "Register"}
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
        Already have an account? <Link to="/login">Login</Link>
      </p>
    </div>
  );
}

export default Register;