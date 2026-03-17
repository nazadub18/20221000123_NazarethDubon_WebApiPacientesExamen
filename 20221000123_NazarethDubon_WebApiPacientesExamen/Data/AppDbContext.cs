using Microsoft.EntityFrameworkCore;

using _20221000123_NazarethDubon_WebApiPacientesExamen.Models;

namespace _20221000123_NazarethDubon_WebApiPacientesExamen.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
    }
}