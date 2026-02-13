using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.DTOs;

namespace sistema_gestao_rh_backend.Services.DepartamentoService
{
    public interface IDepartamentoInterface
    {
        Task<List<Departamento>> GetDepartamentos();
        Task<Departamento> GetDepartamentoPorId(int id);
        
       
        Task<Departamento> CriarDepartamento(DepartamentoCriacaoDto departamentoDto);
        Task<Departamento> EditarDepartamento(Departamento departamento);
        Task<bool> ExcluirDepartamento(int id);
    }
}