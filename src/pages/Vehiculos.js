import React, { useEffect, useState } from "react";
import api from "../api";

function Vehiculos() {
  const [vehiculos, setVehiculos] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    const fetchVehiculos = async () => {
      try {
        const res = await api.get("/vehiculos"); // 🔹 ruta correcta
        setVehiculos(res.data);
      } catch (err) {
        console.error("Error al cargar vehículos:", err.response || err);
        setError("No se pudieron cargar los vehículos ❌");
      }
    };

    fetchVehiculos();
  }, []);

  return (
    <div className="container mt-4">
      <h2>Lista de Vehículos</h2>
      {error && <div className="alert alert-danger">{error}</div>}
      <table className="table table-striped">
        <thead>
          <tr>
            <th>ID</th>
            <th>Marca</th>
            <th>Modelo</th>
          </tr>
        </thead>
        <tbody>
          {vehiculos.map((v) => (
            <tr key={v.id}>
              <td>{v.id}</td>
              <td>{v.marca}</td>
              <td>{v.modelo}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default Vehiculos;
