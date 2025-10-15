<script setup>
import { ref, watchEffect } from 'vue';

// Recibimos 'show' para visibilidad y 'task' con los datos a editar.
const props = defineProps({
  show: {
    type: Boolean,
    default: false
  },
  task: {
    type: Object,
    default: null
  }
});

const emit = defineEmits(['close', 'save-changes']);

const title = ref('');
const description = ref('');

// watchEffect es perfecto para esto: se ejecuta inmediatamente y cada vez que 'props.task' cambia.
// Rellena el formulario cuando se abre el modal con una nueva tarea.
watchEffect(() => {
  if (props.task) {
    title.value = props.task.titulo;
    description.value = props.task.descripcion || '';
  }
});

const handleSubmit = () => {
  if (!title.value.trim()) {
    alert('El título es obligatorio.');
    return;
  }
  // Creamos el objeto de tarea actualizado, manteniendo los campos que no se editan.
  const updatedTask = {
    ...props.task,
    titulo: title.value,
    descripcion: description.value
  };
  emit('save-changes', updatedTask);
};

const handleClose = () => {
  emit('close');
};
</script>

<template>
  <Transition name="modal-fade">
    <div v-if="show" class="modal-overlay" @click.self="handleClose">
      <div class="modal-content">
        <header class="modal-header">
          <h2>Editar Tarea</h2>
          <button @click="handleClose" class="close-button">&times;</button>
        </header>

        <form @submit.prevent="handleSubmit" class="modal-form">
          <div class="form-group">
            <label for="edit-title">Título</label>
            <input id="edit-title" v-model="title" type="text" required />
          </div>
          <div class="form-group">
            <label for="edit-description">Descripción (Opcional)</label>
            <textarea id="edit-description" v-model="description" rows="4"></textarea>
          </div>
          
          <footer class="modal-footer">
            <button type="button" @click="handleClose" class="button-secondary">Cancelar</button>
            <button type="submit" class="button-primary">Guardar Cambios</button>
          </footer>
        </form>
      </div>
    </div>
  </Transition>
</template>

<style scoped>
/* Los estilos para este modal son idénticos a los de CreateTaskModal.vue */
.modal-overlay { position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0, 0, 0, 0.6); display: flex; justify-content: center; align-items: center; z-index: 1000; }
.modal-content { background-color: white; border-radius: 8px; box-shadow: 0 5px 15px rgba(0,0,0,0.3); width: 90%; max-width: 500px; display: flex; flex-direction: column; }
.modal-header { display: flex; justify-content: space-between; align-items: center; padding: 1rem 1.5rem; border-bottom: 1px solid #e0e0e0; }
.modal-header h2 { margin: 0; font-size: 1.25rem; }
.close-button { background: none; border: none; font-size: 2rem; line-height: 1; cursor: pointer; color: #888; }
.modal-form { padding: 1.5rem; display: flex; flex-direction: column; gap: 1rem; }
.form-group { display: flex; flex-direction: column; }
.form-group label { margin-bottom: 0.5rem; font-weight: 600; color: #333; }
.form-group input, .form-group textarea { padding: 0.75rem; border: 1px solid #ccc; border-radius: 4px; font-size: 1rem; }
.modal-footer { display: flex; justify-content: flex-end; gap: 1rem; padding: 1rem 1.5rem; border-top: 1px solid #e0e0e0; background-color: #f9f9f9; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px; }
.button-primary, .button-secondary { padding: 0.75rem 1.5rem; border: none; border-radius: 4px; cursor: pointer; font-weight: 600; }
.button-primary { background-color: #3498db; color: white; }
.button-secondary { background-color: #e0e0e0; color: #333; }
.modal-fade-enter-active, .modal-fade-leave-active { transition: opacity 0.3s ease; }
.modal-fade-enter-from, .modal-fade-leave-to { opacity: 0; }
</style>