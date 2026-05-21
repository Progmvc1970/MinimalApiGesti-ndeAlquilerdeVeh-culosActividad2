import React from "react";
import { BrowserRouter as Router, Routes, Route } from "react-router-dom";
import Login from "./pages/Login";
import Vehiculos from "./pages/Vehiculos";
import PrivateRoute from "./components/PrivateRoute";

function App() {
  return (
    <Router>
      <div className="App">
        <Routes>
          {/* Ruta pública de Login */}
          <Route
            path="/login"
            element={<Login onLogin={() => window.location.href = "/vehiculos"} />}
          />

          {/* Ruta protegida de Vehículos */}
          <Route
            path="/vehiculos"
            element={
              <PrivateRoute>
                <Vehiculos />
              </PrivateRoute>
            }
          />
        </Routes>
      </div>
    </Router>
  );
}

export default App;
