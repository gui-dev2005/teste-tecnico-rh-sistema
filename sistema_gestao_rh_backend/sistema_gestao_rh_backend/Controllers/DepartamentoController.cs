using Microsoft.AspNetCore.Mvc;
using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.Services.DepartamentoService;
using sistema_gestao_rh_backend.DTOs;

namespace sistema_gestao_rh_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartamentoController : ControllerBase
    {
        private readonly IDepartamentoInterface _departamentoService;

        public DepartamentoController(IDepartamentoInterface departamentoService)
        {
            _departamentoService = departamentoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Departamento>>> GetDepartamentos()
        {
            return Ok(await _departamentoService.GetDepartamentos());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Departamento>> GetDepartamento(int id)
        {
            var departamento = await _departamentoService.GetDepartamentoPorId(id);
            if (departamento == null) return NotFound("Departamento não encontrado.");
            return Ok(departamento);
        }

        [HttpPost]
        public async Task<ActionResult<Departamento>> CreateDepartamento(DepartamentoCriacaoDto departamentoDto)
        {
            try
            {
                var novoDepto = await _departamentoService.CriarDepartamento(departamentoDto);
                return CreatedAtAction(nameof(GetDepartamento), new { id = novoDepto.Id }, novoDepto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); 
            }
        }

        [HttpPut]
        public async Task<ActionResult<Departamento>> UpdateDepartamento(Departamento departamento)
        {
            try
            {
                var deptoEditado = await _departamentoService.EditarDepartamento(departamento);
                return Ok(deptoEditado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartamento(int id)
        {
            var sucesso = await _departamentoService.ExcluirDepartamento(id);
            if (!sucesso) return NotFound("Departamento não encontrado.");
            return Ok(sucesso);
        }
    }
}