import { Routes, Route, Navigate } from "react-router-dom";
import Register from "./pages/Register.jsx";
import Login from "./pages/Login.jsx";
import MainPageUrl from "./pages/MainPageUrl.jsx";


function App() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/register" />} />
      <Route path="/register" element={<Register />} />
      <Route path="/login" element={<Login />} />
      <Route path="/mainpageurl" element={<MainPageUrl />} />
      <Route path="*" element={<h2>Not Found</h2>} />
    </Routes>
  );
}

export default App;
