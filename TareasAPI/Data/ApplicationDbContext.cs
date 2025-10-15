using Microsoft.EntityFrameworkCore;
using TareasAPI.Models;

namespace TareasAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet representa una colección de entidades (una tabla) que podemos consultar.
        public DbSet<Tarea> Tareas { get; set; }
    }
}