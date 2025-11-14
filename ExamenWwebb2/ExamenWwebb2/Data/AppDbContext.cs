using ExamenWwebb2.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenWwebb2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Miembro> Miembros => Set<Miembro>();
        public DbSet<Tarea> Tareas => Set<Tarea>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
    }
}
