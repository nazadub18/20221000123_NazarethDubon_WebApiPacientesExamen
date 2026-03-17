using Microsoft.EntityFrameworkCore;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Data;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Models;

namespace _20221000123_NazarethDubon_WebApiPacientesExamen.Repositories
{
    public class PacienteRepository : IPacienteRepository
    {
        private readonly AppDbContext _context;

        public PacienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Paciente>> ObtenerTodos()
        {
            return await _context.Pacientes.ToListAsync();
        }

        public async Task<Paciente> ObtenerPorId(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }

        public async Task Agregar(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();
        }

        public async Task Actualizar(Paciente paciente)
        {
            _context.Pacientes.Update(paciente);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente != null)
            {
                paciente.Activo = false;
                await _context.SaveChangesAsync();
            }
        }
    }
}