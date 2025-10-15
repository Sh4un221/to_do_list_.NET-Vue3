// Controllers/TareasController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasAPI.Data;
using TareasAPI.Models;

[Route("api/[controller]")] // Define la ruta base para este controlador: /api/tareas
[ApiController]
public class TareasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TareasController(ApplicationDbContext context)
    {
        _context = context; // Inyectamos el DbContext para interactuar con la BD
    }

    // GET: api/tareas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas()
    {
        // Explica: Este método responde a una petición GET.
        // Busca todas las tareas en la base de datos y las devuelve.
        return await _context.Tareas.ToListAsync();
    }

    // GET: api/tareas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Tarea>> GetTarea(int id)
    {
        // Explica: Este método responde a GET con un ID.
        // Busca una tarea por su clave primaria.
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
        {
            return NotFound(); // Devuelve un error 404 si no se encuentra.
        }

        return tarea;
    }

    // POST: api/tareas
    [HttpPost]
    public async Task<ActionResult<Tarea>> PostTarea(Tarea tarea)
    {
        // Explica: Este método responde a una petición POST.
        // Agrega la nueva tarea recibida en el cuerpo de la petición.
        _context.Tareas.Add(tarea);
        await _context.SaveChangesAsync(); // Guarda los cambios en la BD.

        // Devuelve un código 201 Created con la nueva tarea y un link a ella.
        return CreatedAtAction(nameof(GetTarea), new { id = tarea.Id }, tarea);
    }

    // PUT: api/tareas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTarea(int id, Tarea tarea)
    {
        // Explica: Este método responde a PUT, para actualizar una entidad completa.
        if (id != tarea.Id)
        {
            return BadRequest(); // Si los IDs no coinciden, es una mala petición.
        }

        _context.Entry(tarea).State = EntityState.Modified; // Marca la entidad como modificada.

        try
        {
            await _context.SaveChangesAsync(); // Intenta guardar los cambios.
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Tareas.Any(e => e.Id == id))
            {
                return NotFound(); // Si no existe mientras guardábamos, 404.
            }
            else
            {
                throw;
            }
        }

        return NoContent(); // Devuelve un 204 No Content, que indica éxito.
    }

    // DELETE: api/tareas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarea(int id)
    {
        // Explica: Este método responde a DELETE.
        var tarea = await _context.Tareas.FindAsync(id);
        if (tarea == null)
        {
            return NotFound(); // Si no existe, no se puede borrar.
        }

        _context.Tareas.Remove(tarea); // Marca la entidad para ser eliminada.
        await _context.SaveChangesAsync(); // Aplica la eliminación en la BD.

        return NoContent(); // Devuelve éxito.
    }
}