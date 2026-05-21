// src/pages/VehiculoDetail.js
import { useState, useEffect } from "react";
import { useParams } from "react-router-dom";
import axios from "axios";

function VehiculoDetail() {
  const { id } = useParams(); // Captura el ID desde la URL
  const [vehiculo, setVehiculo] = useState(null);

  useEffect(() => {
    async function fetchVehiculo() {
      try {
        const response = await axios.get(`http://localhost:5000/api/vehiculos/${id}`);
        setVehiculo(response.data);
      } catch (error) {
        console.error("Error al obtener el vehículo:", error);
      }
    }
    fetchVehiculo();
  }, [id]);

  if (!vehiculo) {
    return (
      <div className="container mt-4">
        <p>Cargando detalles del vehículo...</p>
      </div>
    );
  }

  return (
    <div className="container mt-4">
      <h2>Detalles del Vehículo</h2>
      <div className="card mt-3">
        <div className="card-body">
          <h5 className="card-title">{vehiculo.marca} {vehiculo.modelo}</h5>
          <p className="card-text"><strong>Año:</strong> {vehiculo.anio}</p>
          <p className="card-text"><strong>Color:</strong> {vehiculo.color}</p>
          <p className="card-text"><strong>Precio por día:</strong> ${vehiculo.precioDia}</p>
          <p className="card-text"><strong>Descripción:</strong> {vehiculo.descripcion}</p>
          <a href="/vehiculos" className="btn btn-secondary">Volver al listado</a>
        </div>
      </div>
    </div>
  );
}

export default VehiculoDetail;
