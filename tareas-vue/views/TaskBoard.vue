<script setup>
import { ref, onMounted } from 'vue';
import { getTareas, postTarea, putTarea, deleteTarea } from '../services/api.js';
import draggable from 'vuedraggable';
import TaskCard from '../components/TaskCard.vue';
import CreateTaskModal from '../components/CreateTaskModal.vue';
import EditTaskModal from '../components/EditTaskModal.vue';

// --- ESTADO REACTIVO ---
const estados = ref(['Pendiente', 'En Progreso', 'Completada']);
const tareasPorEstado = ref({});
const cargando = ref(true);
const isModalOpen = ref(false);
const isCreateModalOpen = ref(false);
const isEditModalOpen = ref(false);
const taskToEdit = ref(null); 

// --- FUNCIONES ---

const openModal = () => isModalOpen.value = true;
const closeModal = () => isModalOpen.value = false;
const openCreateModal = () => isCreateModalOpen.value = true;
const closeCreateModal = () => isCreateModalOpen.value = false;

const openEditModal = (tarea) => {
  taskToEdit.value = tarea;
  isEditModalOpen.value = true;
};
const closeEditModal = () => {
  isEditModalOpen.value = false;
  taskToEdit.value = null; // Limpiamos la tarea al cerrar
};

// Función central que recarga y sincroniza el estado visual con el backend.
const obtenerTareas = async () => {
  const isInitialLoad = cargando.value;
  
  try {
    const todasLasTareas = await getTareas();
    
    // Usamos un objeto temporal para evitar redibujados parciales.
    const nuevasTareasPorEstado = {};
    estados.value.forEach(estado => {
      nuevasTareasPorEstado[estado] = [];
    });

    todasLasTareas.forEach(tarea => {
      if (nuevasTareasPorEstado[tarea.estado]) {
        nuevasTareasPorEstado[tarea.estado].push(tarea);
      }
    });
    
    // Reemplazamos el estado de golpe para un redibujado limpio.
    tareasPorEstado.value = nuevasTareasPorEstado;

  } catch (error) {
    alert("No se pudo conectar con la API. ¿Está el backend en ejecución?");
  } finally {
    if (isInitialLoad) {
      cargando.value = false;
    }
  }
};

// Maneja la creación de una tarea nueva.
const handleCreateTask = async (taskData) => {
  try {
    const tareaParaEnviar = { ...taskData, completada: false, estado: "Pendiente" };
    await postTarea(tareaParaEnviar);
    closeModal();
    await obtenerTareas(); // Recargamos para mostrar la nueva tarea.
  } catch (error) {
    console.error("Error al crear la tarea:", error);
    alert("Hubo un error al crear la tarea.");
  }
};

// Maneja la eliminación de una tarea.
const handleEliminarTarea = async (tarea) => {
  try {
    await deleteTarea(tarea.id);
    await obtenerTareas(); // Recargamos para quitar la tarea eliminada.
  } catch (error) {
    console.error("Error al eliminar la tarea:", error);
  }
};

// Maneja el movimiento de una tarea a la siguiente columna mediante el botón.
const handleMoveTask = async (tarea) => {
    const currentIndex = estados.value.findIndex(estado => estado === tarea.estado);
    if (currentIndex < estados.value.length - 1) {
        const nextState = estados.value[currentIndex + 1];
        const tareaActualizada = { ...tarea, estado: nextState, completada: nextState === 'Completada' };
        try {
            await putTarea(tarea.id, tareaActualizada);
            await obtenerTareas(); // Recargamos para reflejar el movimiento.
        } catch(error) {
            console.error("Error al mover la tarea:", error);
        }
    }
};

// Maneja el fin de un arrastre (drag and drop).
const onEndDrag = async (event) => {
  const { item, to } = event;
  const tareaId = parseInt(item.dataset.taskId);
  const nuevoEstado = to.dataset.estado;

  // Usamos .flat() para buscar la tarea fácilmente en todas las columnas.
  const tareaMovida = Object.values(tareasPorEstado.value).flat().find(t => t.id === tareaId);

  // Solo hacemos la llamada a la API si el estado realmente cambió.
  if (tareaMovida && nuevoEstado && tareaMovida.estado !== nuevoEstado) {
    const tareaActualizada = { ...tareaMovida, estado: nuevoEstado, completada: nuevoEstado === 'Completada' };
    try {
      await putTarea(tareaActualizada.id, tareaActualizada);
      // Recargamos para asegurar la consistencia. Aunque draggable actualiza la UI,
      // la recarga asegura que los datos son 100% fieles al backend.
      await obtenerTareas();
    } catch (error) {
      console.error("Error al actualizar por drag and drop:", error);
      alert('Error al guardar el cambio. Se recargarán las tareas.');
      await obtenerTareas(); // Revertimos visualmente recargando.
    }
  }
};

//Maneja la edicion de la tarea.
const handleUpdateTask = async (updatedTask) => {
  try {
    await putTarea(updatedTask.id, updatedTask);
    closeEditModal();
    await obtenerTareas(); // Recargamos para ver los cambios
  } catch (error) {
    console.error("Error al actualizar la tarea:", error);
  }
};

// --- CICLO DE VIDA ---
onMounted(obtenerTareas);
</script>

<template>
  <div class="task-board-container">
    <div v-if="cargando" class="loading">Cargando tareas...</div>
    
    <div v-else class="task-columns">
      <div v-for="estado in estados" :key="estado" class="task-column">
        <header class="column-header">
          <h2>{{ estado }} ({{ tareasPorEstado[estado]?.length || 0 }})</h2>
          <button v-if="estado === 'Pendiente'" @click="openModal" class="add-task-button">+</button>
        </header>
        
        <draggable
          class="task-list-draggable"
          :list="tareasPorEstado[estado]"
          group="tareas"
          item-key="id"
          @end="onEndDrag"
          :data-estado="estado"
        >
          <template #item="{ element: tarea }">
            <TaskCard 
              :tarea="tarea" 
              :data-task-id="tarea.id"
              :current-estado="estado"
              :all-estados="estados"
              @eliminar-tarea="handleEliminarTarea(tarea)"
              @move-task="handleMoveTask(tarea)"
              @edit-task="openEditModal(tarea)"
            />
          </template>
        </draggable>
      </div>
    </div>
  </div>

  <CreateTaskModal 
    :show="isModalOpen" 
    @close="closeModal" 
    @create-task="handleCreateTask" 
  />

  <EditTaskModal 
    :show="isEditModalOpen"
    :task="taskToEdit"
    @close="closeEditModal"
    @save-changes="handleUpdateTask"
  />
</template>

<style scoped>
.task-board-container {
  display: flex;
  flex-direction: column;
  height: 100%;
  width: 100%;
  padding: 1.5rem;
  box-sizing: border-box;
}

.loading {
  text-align: center;
  margin-top: 5rem;
  font-size: 1.5rem;
  color: #555;
}

.task-columns {
  display: flex; 
  flex-direction: row; 
  gap: 1.5rem;
  flex-grow: 1;
  min-height: 0;
}

.task-column {
  background-color: #f4f5f7;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  max-height: 100%;
  flex: 1 1 0;
  min-width: 300px;
}

.column-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0 1rem;
  border-bottom: 2px solid #ddd;
  flex-shrink: 0;
}

.column-header h2 {
  margin: 0;
  padding: 1rem 0;
  color: #333;
  font-size: 1.1em;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.add-task-button {
  background-color: #3498db;
  color: white;
  border: none;
  border-radius: 50%;
  width: 28px;
  height: 28px;
  font-size: 1.5rem;
  line-height: 28px;
  text-align: center;
  cursor: pointer;
  transition: background-color 0.2s;
  flex-shrink: 0;
}
.add-task-button:hover {
  background-color: #2980b9;
}

.task-list-draggable {
  padding: 0.5rem;
  flex-grow: 1;
  overflow-y: auto; 
  min-height: 50px;
}

/* --- Media Query para Responsive en Móvil --- */
@media (max-width: 768px) {
  .task-board-container {
    padding: 1rem;
  }
  .task-columns {

    flex-direction: column;
  }
  .task-column {
    min-width: unset; 
  }
}
</style>