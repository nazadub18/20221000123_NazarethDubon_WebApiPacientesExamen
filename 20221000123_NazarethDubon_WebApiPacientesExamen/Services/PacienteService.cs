using _20221000123_NazarethDubon_WebApiPacientesExamen.Models;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Repositories;

namespace _20221000123_NazarethDubon_WebApiPacientesExamen.Services
{
    public class PacienteService : IPacienteService
    {
        private readonly IPacienteRepository _repository;
        private readonly PacienteDomainService _domainService;

        public PacienteService(IPacienteRepository repository, PacienteDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<IEnumerable<Paciente>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<Paciente> ObtenerPorId(int id)
        {
            return await _repository.ObtenerPorId(id);
        }

        public async Task Agregar(Paciente paciente)
        {
            _domainService.Validar(paciente);
            await _repository.Agregar(paciente);
        }

        public async Task Actualizar(Paciente paciente)
        {
            _domainService.Validar(paciente);
            await _repository.Actualizar(paciente);
        }

        public async Task Eliminar(int id)
        {
            await _repository.Eliminar(id);
        }
    }
}