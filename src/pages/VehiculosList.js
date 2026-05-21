// src/pages/VehiculosList.js
import { useState, useEffect } from "react";
import { getVehiculos } from "../services/vehiculosService";
import VehiculoCard from "../components/VehiculoCard";

function VehiculosList() {
  const [vehiculos, setVehiculos] = useState([]);

  useEffect(() => {
    async function fetchData() {
      const data = await getVehiculos();
      setVehiculos(data);
    }
    fetchData();
  }, []);

  return (
    <div className="container mt-4">
      <h2 className="mb-4">Listado de Vehículos</h2>
      <div className="row">
        {vehiculos.map(v => (
          <div className="col-md-4" key={v.id}>
            <VehiculoCard vehiculo={v} />
          </div>
        ))}
      </div>
    </div>
  );
}

export default VehiculosList;