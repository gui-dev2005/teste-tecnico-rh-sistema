using Microsoft.EntityFrameworkCore;
using sistema_gestao_rh_backend.Data;
using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.DTOs;

namespace sistema_gestao_rh_backend.Services.DepartamentoService
{
    public class DepartamentoService : IDepartamentoInterface
    {
        private readonly AppDbContext _context;

        public DepartamentoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Departamento>> GetDepartamentos()
        {
            return await _context.Departamentos.ToListAsync();
        }

        public async Task<Departamento> GetDepartamentoPorId(int id)
        {
            return await _context.Departamentos.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Departamento> CriarDepartamento(DepartamentoCriacaoDto dto)
        {
            
            if (_context.Departamentos.Any(d => d.Sigla == dto.Sigla))
            {
                throw new Exception("Já existe um departamento com esta Sigla.");
            }
            if (_context.Departamentos.Any(d => d.Nome == dto.Nome))
            {
                throw new Exception("Já existe um departamento com este Nome.");
            }

            var novoDepartamento = new Departamento
            {
                Nome = dto.Nome,
                Sigla = dto.Sigla
            };

            _context.Departamentos.Add(novoDepartamento);
            await _context.SaveChangesAsync();

            return novoDepartamento;
        }

        public async Task<Departamento> EditarDepartamento(Departamento departamento)
        {
            var deptoBanco = await _context.Departamentos.FindAsync(departamento.Id);
            if (deptoBanco == null) throw new Exception("Departamento não encontrado.");

            
            if (_context.Departamentos.Any(d => d.Sigla == departamento.Sigla && d.Id != departamento.Id))
            {
                 throw new Exception("Já existe outro departamento com esta Sigla.");
            }

            deptoBanco.Nome = departamento.Nome;
            deptoBanco.Sigla = departamento.Sigla;

            _context.Departamentos.Update(deptoBanco);
            await _context.SaveChangesAsync();

            return deptoBanco;
        }

        public async Task<bool> ExcluirDepartamento(int id)
        {
             var deptoBanco = await _context.Departamentos.FindAsync(id);
             if (deptoBanco == null) return false;

             _context.Departamentos.Remove(deptoBanco);
             await _context.SaveChangesAsync();
             return true;
        }
    }
}