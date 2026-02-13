using Microsoft.AspNetCore.Http; 

namespace sistema_gestao_rh_backend.DTOs
{
    public class FuncionarioCriacaoDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Rg { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
        public IFormFile? Foto { get; set; } 
    }
}