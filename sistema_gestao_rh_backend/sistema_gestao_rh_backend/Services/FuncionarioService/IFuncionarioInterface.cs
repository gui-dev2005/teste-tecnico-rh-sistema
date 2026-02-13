using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.DTOs;
using Microsoft.AspNetCore.Http; // Adicione este using

namespace sistema_gestao_rh_backend.Services.FuncionarioService
{
    public interface IFuncionarioInterface
    {
        Task<List<Funcionario>> GetFuncionarios();
        Task<Funcionario> GetFuncionarioPorId(int id);
        Task<List<Funcionario>> GetFuncionariosPorDepartamento(int departamentoId);
        Task<Funcionario> CriarFuncionario(FuncionarioCriacaoDto funcionarioDto);
        
       
        Task<Funcionario> EditarFuncionario(Funcionario funcionario, IFormFile? foto); 
        
        Task<bool> ExcluirFuncionario(int id);
    }
}