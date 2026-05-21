import { useState } from "react";
import axios from "axios";


function Login() {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      // 🔹 Ajusta la ruta según lo que viste en Swagger
      const res = await axios.post("https://localhost:5001/api/auth/login", {
        username,
        password
      });

      // 🔹 Guardar el token JWT
      localStorage.setItem("token", res.data.token);

      alert("Login exitoso ✅");
      window.location.href = "/vehiculos"; // Redirigir a Vehículos
    } catch (err) {
      console.error("Error en login:", err);
      alert("Credenciales inválidas ❌ o error de conexión");
    }
  };

  return (
    <div className="container mt-4">
      <h2>Login</h2>
      <form onSubmit={handleLogin}>
        <div className="mb-3">
          <label>Usuario</label>
          <input
            type="text"
            className="form-control"
            value={username}
            onChange={e => setUsername(e.target.value)}
            placeholder="Digite su usuario"
          />
        </div>
        <div className="mb-3">
          <label>Contraseña</label>
          <input
            type="password"
            className="form-control"
            value={password}
            onChange={e => setPassword(e.target.value)}
            placeholder="Digite su contraseña"
          />
        </div>
        <button type="submit" className="btn btn-primary">Ingresar</button>
      </form>
    </div>
  );
}

// 🔹 Exportación correcta para que App.js lo pueda usar
export default Login;

