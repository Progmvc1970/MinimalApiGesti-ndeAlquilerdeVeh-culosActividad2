import { useState, useEffect } from "react";
import api from "../api";

function AdminPanel() {
  const [vehiculos, setVehiculos] = useState([]);
  const [nuevoVehiculo, setNuevoVehiculo] = useState({
    marca: "", modelo: "", anio: "", color: "", precioDia: "", descripcion: ""
  });
  const [vehiculoEdit, setVehiculoEdit] = useState(null);
  const [toast, setToast] = useState({ show: false, message: "", type: "" });

  useEffect(() => {
    fetchVehiculos();
  }, []);

  async function fetchVehiculos() {
    try {
      const response = await api.get("/vehiculos");
      setVehiculos(response.data);
    } catch {
      showToast("Error al cargar vehículos", "error");
    }
  }

  const showToast = (message, type) => {
    setToast({ show: true, message, type });
    setTimeout(() => setToast({ show: false, message: "", type: "" }), 3000);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      await api.post("/vehiculos", nuevoVehiculo);
      fetchVehiculos();
      setNuevoVehiculo({ marca: "", modelo: "", anio: "", color: "", precioDia: "", descripcion: "" });
      showToast("Vehículo registrado con éxito", "success");
    } catch {
      showToast("Error al registrar vehículo", "error");
    }
  };

  const handleSave = async () => {
    try {
      await api.put(`/vehiculos/${vehiculoEdit.id}`, vehiculoEdit);
      fetchVehiculos();
      setVehiculoEdit(null);
      showToast("Vehículo actualizado con éxito", "success");
    } catch {
      showToast("Error al actualizar vehículo", "error");
    }
  };

  const handleDelete = async (id) => {
    try {
      await api.delete(`/vehiculos/${id}`);
      fetchVehiculos();
      showToast("Vehículo eliminado con éxito", "success");
    } catch {
      showToast("Error al eliminar vehículo", "error");
    }
  };

  return (
    <div className="container mt-4">
      <h2>Panel de Administración</h2>

      {/* Formulario de registro */}
      <form onSubmit={handleSubmit} className="mb-4">
        <div className="row">
          <div className="col">
            <input type="text" className="form-control" placeholder="Marca"
              value={nuevoVehiculo.marca}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, marca: e.target.value })} />
          </div>
          <div className="col">
            <input type="text" className="form-control" placeholder="Modelo"
              value={nuevoVehiculo.modelo}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, modelo: e.target.value })} />
          </div>
          <div className="col">
            <input type="number" className="form-control" placeholder="Año"
              value={nuevoVehiculo.anio}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, anio: e.target.value })} />
          </div>
        </div>
        <div className="row mt-2">
          <div className="col">
            <input type="text" className="form-control" placeholder="Color"
              value={nuevoVehiculo.color}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, color: e.target.value })} />
          </div>
          <div className="col">
            <input type="number" className="form-control" placeholder="Precio por día"
              value={nuevoVehiculo.precioDia}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, precioDia: e.target.value })} />
          </div>
          <div className="col">
            <input type="text" className="form-control" placeholder="Descripción"
              value={nuevoVehiculo.descripcion}
              onChange={(e) => setNuevoVehiculo({ ...nuevoVehiculo, descripcion: e.target.value })} />
          </div>
        </div>
        <button type="submit" className="btn btn-primary mt-3">Registrar Vehículo</button>
      </form>

      {/* Tabla de vehículos */}
      <table className="table table-striped">
        <thead>
          <tr>
            <th>Marca</th><th>Modelo</th><th>Año</th><th>Color</th><th>Precio/Día</th><th>Descripción</th><th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          {vehiculos.map((v) => (
            <tr key={v.id}>
              <td>{v.marca}</td>
              <td>{v.modelo}</td>
              <td>{v.anio}</td>
              <td>{v.color}</td>
              <td>{v.precioDia}</td>
              <td>{v.descripcion}</td>
              <td>
                <button className="btn btn-warning btn-sm me-2" onClick={() => setVehiculoEdit(v)}>Editar</button>
                <button className="btn btn-danger btn-sm" onClick={() => handleDelete(v.id)}>Eliminar</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      {/* Modal de edición */}
      {vehiculoEdit && (
        <div className="modal show d-block" tabIndex="-1">
          <div className="modal-dialog">
            <div className="modal-content">
              <div className="modal-header">
                <h5 className="modal-title">Editar Vehículo</h5>
                <button type="button" className="btn-close" onClick={() => setVehiculoEdit(null)}></button>
              </div>
              <div className="modal-body">
                <input type="text" className="form-control mb-2" placeholder="Marca"
                  value={vehiculoEdit.marca}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, marca: e.target.value })} />
                <input type="text" className="form-control mb-2" placeholder="Modelo"
                  value={vehiculoEdit.modelo}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, modelo: e.target.value })} />
                <input type="number" className="form-control mb-2" placeholder="Año"
                  value={vehiculoEdit.anio}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, anio: e.target.value })} />
                <input type="text" className="form-control mb-2" placeholder="Color"
                  value={vehiculoEdit.color}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, color: e.target.value })} />
                <input type="number" className="form-control mb-2" placeholder="Precio por día"
                  value={vehiculoEdit.precioDia}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, precioDia: e.target.value })} />
                <input type="text" className="form-control mb-2" placeholder="Descripción"
                  value={vehiculoEdit.descripcion}
                  onChange={(e) => setVehiculoEdit({ ...vehiculoEdit, descripcion: e.target.value })} />
              </div>
              <div className="modal-footer">
                <button className="btn btn-secondary" onClick={() => setVehiculoEdit(null)}>Cancelar</button>
                <button className="btn btn-success" onClick={handleSave}>Guardar cambios</button>
              </div>
            </div>
          </div>
        </div>
      )}

      {/* Toast */}
      {toast.show && (
        <div className={`toast align-items-center text-bg-${toast.type} show position-fixed bottom-0 end-0 m-3`}>
          <div className="d-flex">
            <div className="toast-body">{toast.message}</div>
            <button type="button" className="btn-close me-2 m-auto" onClick={() => setToast({ show: false, message: "", type: "" })}></button>
          </div>
        </div>
      )}
    </div>
  );
}

export default AdminPanel;
