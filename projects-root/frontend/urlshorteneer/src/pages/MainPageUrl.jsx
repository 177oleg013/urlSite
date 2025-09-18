import React, { useState, useEffect } from "react";
import { Link } from "react-router-dom";
import "./MainPages.css";

function MainPageUrl() {
  const [urls, setUrls] = useState([]); // список скорочених URL
  const [newUrl, setNewUrl] = useState(""); // новий URL для додавання
  const [error, setError] = useState(""); // повідомлення про помилку
  const [selectedUrl, setSelectedUrl] = useState(null); // для відображення модалки
  const [loading, setLoading] = useState(false); // стан кнопки "Shorten"
  const [fetching, setFetching] = useState(false); // стан завантаження таблиці

  let isGuest; // флаг гостя

  // Отримуємо токен для запитів (гостьовий або користувацький)
  const getToken = async () => {
    if (isGuest) {
      try {
        const guestRes = await fetch("http://localhost:5158/api/Auth/guest-token", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
        });
        if (!guestRes.ok) throw new Error("Не вдалося отримати токен гостя");
        const guestData = await guestRes.json();
        return guestData.Token;
      } catch (err) {
        console.error(err);
        setError("Не вдалося отримати токен гостя");
        return null;
      }
    } else {
      const user = JSON.parse(localStorage.getItem("user"));
      return user?.token || null;
    }
  };

  // Завантаження списку URL з сервера
  const fetchUrls = async () => {
    setFetching(true);
    setError("");

    try {
      isGuest = localStorage.getItem("guest") === "true";
      const token = await getToken();
      if (!token) throw new Error("Token not available");

      const res = await fetch(
        `http://localhost:5158/api/ShortUrls?isGuest=${isGuest}`,
        {
          headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`,
          },
        }
      );

      if (!res.ok) throw new Error("Failed to load URLs");

      const data = await res.json();
      setUrls(
        data.map((u) => ({
          id: u.id,
          original: u.original,
          short: u.short,
          createdBy: u.createdBy,
          createdDate: u.createdDate,
        }))
      );
    } catch (err) {
      console.error(err);
      setError("Не вдалося завантажити посилання");
    } finally {
      setFetching(false);
    }
  };

  useEffect(() => {
    fetchUrls(); // завантажуємо URL при завантаженні сторінки
  }, []);

  // Додавання нового URL
  const handleAdd = async () => {
    if (!newUrl.trim()) return;
    if (isGuest) {
      alert("Guest users cannot add records!");
      return;
    }

    let token = await getToken();
    if (!token) return;

    try {
      new URL(newUrl.trim()); // перевірка на валідний URL
    } catch {
      setError("Невірний формат URL");
      return;
    }

    setLoading(true);
    setError("");

    try {
      const res = await fetch("http://localhost:5158/api/ShortUrls", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          "Authorization": `Bearer ${token}`,
        },
        body: JSON.stringify({ originalUrl: newUrl.trim() }),
      });

      if (!res.ok) {
        const err = await res.text();
        setError("Не вдалося створити посилання: " + err);
        return;
      }

      const createdUrl = await res.json();
      setUrls([
        ...urls,
        {
          id: createdUrl.id,
          original: createdUrl.original,
          short: createdUrl.short,
          createdBy: createdUrl.createdBy,
          createdDate: createdUrl.createdDate,
        },
      ]);

      setNewUrl("");
    } catch (err) {
      console.error(err);
      setError("Помилка з'єднання з сервером");
    } finally {
      setLoading(false);
    }
  };

  // Видалення URL
  const handleDelete = async (id) => {
    if (isGuest) {
      alert("Guest users cannot delete records!");
      return;
    }

    const token = await getToken();
    if (!token) return;

    try {
      const res = await fetch(`http://localhost:5158/api/ShortUrls/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` },
      });

      if (res.ok) {
        setUrls(urls.filter((u) => u.id !== id)); // оновлюємо список після видалення
        if (selectedUrl?.id === id) setSelectedUrl(null);
      } else {
        const err = await res.text();
        setError("Не вдалося видалити посилання: " + err);
      }
    } catch (err) {
      console.error(err);
      setError("Помилка з'єднання з сервером");
    }
  };

  const sortedUrls = [...urls].sort(
    (a, b) => new Date(b.createdDate) - new Date(a.createdDate) // сортування за датою створення
  );

  return (
    <div className="main-container">
      <header className="main-header">
        <h1 className="app-title">URL Shortener</h1>
        <nav className="nav-links">
          <Link to="/about" className="nav-link">
            About
          </Link>
          <Link to="/login" className="nav-link logout">
            Logout
          </Link>
        </nav>
      </header>

      <section id="addUrlSection">
        <h2>Add new URL</h2>
        <div className="add-url-form">
          <input
            type="text"
            placeholder="Enter URL..."
            value={newUrl}
            onChange={(e) => setNewUrl(e.target.value)}
          />
          <button onClick={handleAdd} className={loading ? "loading" : ""} disabled={loading}>
            {loading ? "Processing..." : "Shorten"}
          </button>
        </div>
        {error && <p className="error-text">{error}</p>}
      </section>

      <section>
        <h2 className="table-title">Short URLs</h2>
        {fetching ? (
          <p>Loading...</p>
        ) : (
          <table id="urlsTable">
            <thead>
              <tr>
                <th>Original URL</th>
                <th>Short URL</th>
                <th>Created By</th>
                <th>Created Date</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {sortedUrls.map((u) => (
                <tr key={u.id}>
                  <td>{u.original}</td>
                  <td className="short-url">{u.short}</td>
                  <td>{u.createdBy}</td>
                  <td>{u.createdDate}</td>
                  <td>
                    <button onClick={() => setSelectedUrl(u)} className="view-btn">
                      View
                    </button>
                    <button onClick={() => handleDelete(u.id)} className="delete-btn">
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      {selectedUrl && (
        <div className="modalOverlay" onClick={() => setSelectedUrl(null)}>
          <div className="modalBox" onClick={(e) => e.stopPropagation()}>
            <h3>URL Info</h3>
            <p>
              <b>Original:</b> {selectedUrl.original}
            </p>
            <p>
              <b>Short:</b> {selectedUrl.short}
            </p>
            <p>
              <b>Created By:</b> {selectedUrl.createdBy}
            </p>
            <p>
              <b>Created Date:</b> {selectedUrl.createdDate}
            </p>
            <div className="modal-footer">
              <button onClick={() => setSelectedUrl(null)}>Close</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}

export default MainPageUrl;