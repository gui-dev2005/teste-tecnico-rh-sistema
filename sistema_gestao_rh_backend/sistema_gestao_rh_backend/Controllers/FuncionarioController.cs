using Microsoft.AspNetCore.Mvc;
using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.Services.FuncionarioService; 
using sistema_gestao_rh_backend.DTOs;

namespace sistema_gestao_rh_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly IFuncionarioInterface _funcionarioService;

        public FuncionarioController(IFuncionarioInterface funcionarioService)
        {
            _funcionarioService = funcionarioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Funcionario>>> GetFuncionarios()
        {
            return Ok(await _funcionarioService.GetFuncionarios());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Funcionario>> GetFuncionario(int id)
        {
            var funcionario = await _funcionarioService.GetFuncionarioPorId(id);
            if (funcionario == null) return NotFound("Funcionário não encontrado.");
            return Ok(funcionario);
        }

        [HttpPost]
        public async Task<ActionResult<Funcionario>> CreateFuncionario(FuncionarioCriacaoDto funcionarioDto)
        {
            try
            {
                var novoFunc = await _funcionarioService.CriarFuncionario(funcionarioDto);
                return CreatedAtAction(nameof(GetFuncionario), new { id = novoFunc.Id }, novoFunc);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        

        [HttpPut("{id}")]
public async Task<ActionResult<Funcionario>> UpdateFuncionario(int id, [FromForm] Funcionario funcionario, IFormFile? arquivo)
{
    if (funcionario.Id == 0) funcionario.Id = id;

    if (id != funcionario.Id)
        return BadRequest("O ID da URL é diferente do ID do corpo da requisição.");

    
    var response = await _funcionarioService.EditarFuncionario(funcionario, arquivo);
    
    return Ok(response);
}

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFuncionario(int id)
        {
            var sucesso = await _funcionarioService.ExcluirFuncionario(id);
            if (!sucesso) return NotFound("Funcionário não encontrado.");
            return Ok(sucesso);
        }
    }
}