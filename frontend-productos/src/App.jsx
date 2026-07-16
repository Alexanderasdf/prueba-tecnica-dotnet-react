import { useState } from "react";
import "./App.css";
import axios from "axios";

function App() {

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");


  const login = async (e) => {
    e.preventDefault();

    try {
        const response = await axios.post(
            "http://localhost:7041/api/auth/login",
            {
                email,
                password
            }
        );

        localStorage.setItem("token", response.data.token);

        alert("Inicio de sesión correcto");
    } catch (error) {
        alert("Credenciales incorrectas");
    }
};

  return (
    <main className="login-page">
      <form className="login-card" onSubmit={login}>
        <h1>Iniciar sesión</h1>

        <label>Correo electrónico</label>
        <input
          type="email"
          placeholder="admin@test.com"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />

        <label>Contraseña</label>
        <input
          type="password"
          placeholder="Ingrese su contraseña"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />

        <button type="submit">Ingresar</button>
      </form>
    </main>
  );
}

export default App;