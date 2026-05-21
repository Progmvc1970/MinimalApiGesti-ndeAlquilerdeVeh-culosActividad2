import React, { useState } from "react";
import api from "../api"; // Axios configurado con baseURL y token

function VehiculoForm() {
  const [marca, setMarca] = useState("");
  const [modelo, setModelo] = useState("");
  const [anio, setAnio] = useState("");
  const [precioAlquiler, setPrecioAlquiler] = useState("");
  const [mensaje, setMensaje] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      const nuevoVehiculo = {
        marca,
        modelo,
        anio: parseInt(anio),
        precioAlquiler: parseFloat(precioAlquiler)
      };

      await api.post("/vehiculos", nuevoVehiculo); // 🔹 POST protegido
      setMensaje("Vehículo registrado exitosamente ✅");

      // limpiar formulario
      setMarca("");
      setModelo("");
      setAnio("");
      setPrecioAlquiler("");
    } catch (err) {
      console.error("Error al registrar vehículo:", err);
      setMensaje("Error al registrar vehículo ❌");
    }
  };

  return (
    <div className="container mt-4">
      <h2>Registrar Vehículo</h2>
      {mensaje && <div className="alert alert-info">{mensaje}</div>}
      <form onSubmit={handleSubmit}>
        <div className="mb-3">
          <label>Marca</label>
          <input
            type="text"
            className="form-control"
            value={marca}
            onChange={(e) => setMarca(e.target.value)}
            required
          />
        </div>
        <div className="mb-3">
          <label>Modelo</label>
          <input
            type="text"
            className="form-control"
            value={modelo}
            onChange={(e) => setModelo(e.target.value)}
            required
          />
        </div>
        <div className="mb-3">
          <label>Año</label>
          <input
            type="number"
            className="form-control"
            value={anio}
            onChange={(e) => setAnio(e.target.value)}
            required
          />
        </div>
        <div className="mb-3">
          <label>Precio Alquiler</label>
          <input
            type="number"
            step="0.01"
            className="form-control"
            value={precioAlquiler}
            onChange={(e) => setPrecioAlquiler(e.target.value)}
            required
          />
        </div>
        <button type="submit" className="btn btn-success">Registrar</button>
      </form>
    </div>
  );
}

export default VehiculoForm;
