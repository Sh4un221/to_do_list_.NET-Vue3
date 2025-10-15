<script setup>
import { computed } from 'vue';

const props = defineProps({
  tarea: {
    type: Object,
    required: true
  },
  currentEstado: {
    type: String,
    required: true
  },
  allEstados: {
    type: Array,
    required: true
  }
});

const emit = defineEmits(['eliminar-tarea', 'move-task', 'edit-task']);

const isLastColumn = computed(() => {
  const currentIndex = props.allEstados.findIndex(estado => estado === props.currentEstado);
  return currentIndex >= props.allEstados.length - 1;
});

const onEliminarTarea = () => {
  emit('eliminar-tarea');
};

const onMoveTask = () => {
  emit('move-task');
};

const onEditTask = () => {
  emit('edit-task');
};
</script>

<template>
  <div class="task-card">
    <div class="card-content">
      <h3>{{ tarea.titulo }}</h3>
      <p v-if="tarea.descripcion">{{ tarea.descripcion }}</p>
    </div>
    <div class="card-actions">
      <button 
        @click="onEditTask" 
        class="action-button edit-button"
        :disabled="currentEstado === 'Completada'"
        title="No se pueden editar tareas completadas"
      >
        Editar
      </button>

      <button @click="onEliminarTarea" class="action-button delete-button">Eliminar</button>
      
      <button v-if="!isLastColumn" @click="onMoveTask" class="action-button move-button">
        Mover &rarr;
      </button>
    </div>
  </div>
</template>

<style scoped>
.task-card {
  background-color: white;
  padding: 1rem;
  margin-bottom: 1rem;
  border-radius: 6px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.1);
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  cursor: grab;
  border-left: 5px solid transparent;
}

.card-content h3 {
  margin: 0;
  font-size: 1.1em;
}

.card-content p {
  margin: 0.25rem 0 0;
  color: #666;
  font-size: 0.9em;
  white-space: pre-wrap;
}

.card-actions {
  display: flex;
  justify-content: flex-end;
  gap: 0.5rem;
  margin-top: 0.75rem;
  flex-wrap: wrap;
}

.action-button {
  padding: 0.5rem 0.75rem;
  border: 1px solid transparent;
  border-radius: 4px;
  cursor: pointer;
  font-weight: 500;
  transition: all 0.2s;
  background-color: transparent;
}

.delete-button {
  color: #e74c3c;
}
.delete-button:hover {
  background-color: #fce8e6;
}

.move-button {
  color: #3f51b5;
}
.move-button:hover {
  background-color: #e8eaf6;
}

.edit-button {
  color: #6c757d;
}
.edit-button:hover {
  background-color: #f1f3f5;
}


.action-button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  background-color: transparent; 
}
</style>