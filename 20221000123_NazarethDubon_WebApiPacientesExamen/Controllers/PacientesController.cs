using Microsoft.AspNetCore.Mvc;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Models;
using _20221000123_NazarethDubon_WebApiPacientesExamen.Services;

namespace _20221000123_NazarethDubon_WebApiPacientesExamen.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _service;

        public PacientesController(IPacienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var pacientes = await _service.ObtenerTodos();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var paciente = await _service.ObtenerPorId(id);
            if (paciente == null)
                return NotFound("Paciente no encontrado.");
            return Ok(paciente);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar(Paciente paciente)
        {
            try
            {
                await _service.Agregar(paciente);
                return Ok("Paciente agregado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, Paciente paciente)
        {
            try
            {
                paciente.Id = id;
                await _service.Actualizar(paciente);
                return Ok("Paciente actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _service.Eliminar(id);
                return Ok("Paciente eliminado/inactivado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}