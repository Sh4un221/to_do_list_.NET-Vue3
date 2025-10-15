<script setup>
import TaskBoard from '../views/TaskBoard.vue';
</script>

<template>
  <div class="app-layout">
    <header class="app-header">
      <h1>Gestor de Tareas Full Stack</h1>
    </header>
    
    <main class="app-main-content">
      <TaskBoard />
    </main>
  </div>
</template>

<style>
/* Estilos globales para el layout de la aplicación */
html, body, #app {
  height: 100%;
  margin: 0;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
  background-color: #f0f2f5;
  color: #333;
}

.app-layout {
  height: 100%;
  display: flex;
  flex-direction: column;
  /* Evita que la página entera tenga scroll en la vista de escritorio */
  overflow: hidden; 
}

.app-header {
  background-color: #4A5568;
  color: white;
  padding: 1rem 0;
  text-align: center;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  /* Evita que el header se encoja */
  flex-shrink: 0; 
}

.app-main-content {
  /* Hace que el contenido principal ocupe todo el espacio restante */
  flex-grow: 1;
  /* El padding ahora se controla dentro del TaskBoard para mejor manejo del scroll */
  padding: 0;
  /* Es crucial para que el contenido hijo (TaskBoard) pueda usar height: 100% */
  display: flex;
  /* Oculta cualquier desbordamiento, el scroll se manejará dentro del TaskBoard */
  overflow: hidden;
}

/* --- Media Query para Responsive en Móvil --- */
@media (max-width: 768px) {
  /* En móvil, permitimos que la página crezca y tenga scroll vertical normal */
  html, body, #app, .app-layout {
    height: auto;
    overflow: visible;
  }
  .app-main-content {
    padding: 0; /* El padding lo manejará el TaskBoard */
    overflow: visible;
  }
}
</style>