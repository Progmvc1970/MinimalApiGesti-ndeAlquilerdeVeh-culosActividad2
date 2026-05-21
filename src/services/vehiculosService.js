import axios from "axios";

const API_URL = "http://localhost:5000/api/vehiculos";

export async function getVehiculos() {
  return (await axios.get(API_URL)).data;
}

export async function getVehiculoById(id) {
  return (await axios.get(`${API_URL}/${id}`)).data;
}

export async function createVehiculo(data) {
  return (await axios.post(API_URL, data)).data;
}

export async function updateVehiculo(id, data) {
  await axios.put(`${API_URL}/${id}`, data);
}

export async function deleteVehiculo(id) {
  await axios.delete(`${API_URL}/${id}`);
}
