using _20221000123_NazarethDubon_WebApiPacientesExamen.Models;

namespace _20221000123_NazarethDubon_WebApiPacientesExamen.Repositories
{
    public interface IPacienteRepository
    {
        Task<IEnumerable<Paciente>> ObtenerTodos();
        Task<Paciente> ObtenerPorId(int id);
        Task Agregar(Paciente paciente);
        Task Actualizar(Paciente paciente);
        Task Eliminar(int id);
    }
}