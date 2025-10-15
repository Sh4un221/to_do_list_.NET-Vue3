import axios from 'axios';

const apiClient = axios.create({
  baseURL: 'http://localhost:5152/api', 
  headers: {
    'Content-Type': 'application/json'
  }
});

/**
 * Endpoint para: GET /tareas
 * Obtiene todas las tareas.
 */
export const getTareas = async () => {
  try {
    const response = await apiClient.get('/tareas');
    return response.data;
  } catch (error) {
    console.error('Error en getTareas:', error);
    throw error;
  }
};

/**
 * Endpoint para: GET /tareas/{id}
 * Obtiene una tarea por su ID.
 */
export const getTarea = async (id) => {
  try {
    const response = await apiClient.get(`/tareas/${id}`);
    return response.data;
  } catch (error) {
    console.error(`Error en getTarea con id ${id}:`, error);
    throw error;
  }
};

/**
 * Endpoint para: POST /tareas
 * Crea una nueva tarea.
 * @param {object} tareaData - El objeto de la tarea a crear (sin el id).
 */
export const postTarea = async (tareaData) => {
  try {
    const response = await apiClient.post('/tareas', tareaData);
    return response.data;
  } catch (error) {
    console.error('Error en postTarea:', error);
    throw error;
  }
};

/**
 * Endpoint para: PUT /tareas/{id}
 * Actualiza una tarea existente.
 * @param {number} id - El ID de la tarea a actualizar.
 * @param {object} tareaData - El objeto completo de la tarea con los datos actualizados.
 */
export const putTarea = async (id, tareaData) => {
  try {
    await apiClient.put(`/tareas/${id}`, tareaData);
  } catch (error) {
    console.error(`Error en putTarea con id ${id}:`, error);
    throw error;
  }
};

/**
 * Endpoint para: DELETE /tareas/{id}
 * Elimina una tarea.
 * @param {number} id - El ID de la tarea a eliminar.
 */
export const deleteTarea = async (id) => {
  try {
    await apiClient.delete(`/tareas/${id}`);
  } catch (error) {
    console.error(`Error en deleteTarea con id ${id}:`, error);
    throw error;
  }
};