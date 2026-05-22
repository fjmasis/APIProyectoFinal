using APIProyectoFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace APIProyectoFinal.Database
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Ausencia> Ausencias { get; set; }
        public DbSet<Evaluacion> Evaluaciones { get; set; }
        public DbSet<Gestion> Gestiones { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Empleado>().HasKey(e => e.ID_Empleado);
            modelBuilder.Entity<Asistencia>().HasKey(a => a.ID_Asistencia);
            modelBuilder.Entity<Ausencia>().HasKey(a => a.ID_Ausencia);
            modelBuilder.Entity<Evaluacion>().HasKey(e => e.ID_Evaluacion);
            modelBuilder.Entity<Gestion>().HasKey(g => g.ID_Gestion);
            modelBuilder.Entity<Usuario>().HasKey(u => u.ID_Usuario);
        }
    }
}
