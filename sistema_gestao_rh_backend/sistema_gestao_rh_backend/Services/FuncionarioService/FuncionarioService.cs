using Microsoft.EntityFrameworkCore;
using sistema_gestao_rh_backend.Data;
using sistema_gestao_rh_backend.Models;
using sistema_gestao_rh_backend.DTOs;

namespace sistema_gestao_rh_backend.Services.FuncionarioService
{
    public class FuncionarioService : IFuncionarioInterface
    {
        private readonly AppDbContext _context;

        public FuncionarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Funcionario>> GetFuncionarios()
        {
            return await _context.Funcionarios.Include(f => f.Departamento).ToListAsync();
        }

        public async Task<Funcionario> GetFuncionarioPorId(int id)
        {
            return await _context.Funcionarios.Include(f => f.Departamento)
                         .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Funcionario>> GetFuncionariosPorDepartamento(int departamentoId)
        {
             return await _context.Funcionarios
                          .Include(f => f.Departamento)
                          .Where(f => f.DepartamentoId == departamentoId)
                          .ToListAsync();
        }

        public async Task<Funcionario> CriarFuncionario(FuncionarioCriacaoDto dto)
        {
            if (_context.Funcionarios.Any(f => f.Rg == dto.Rg))
            {
                throw new Exception("Já existe um funcionário com este RG.");
            }
             if (_context.Funcionarios.Any(f => f.Nome == dto.Nome))
            {
                throw new Exception("Já existe um funcionário com este Nome.");
            }

            string caminhoFoto = "";

            try
            {
                if (dto.Foto != null)
                {
                    string nomeArquivo = Guid.NewGuid().ToString() + Path.GetExtension(dto.Foto.FileName);
                    string caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/fotos");

                    if (!Directory.Exists(caminhoPasta))
                    {
                        Directory.CreateDirectory(caminhoPasta);
                    }

                    string caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);

                    using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                    {
                        await dto.Foto.CopyToAsync(stream);
                    }

                    
                    caminhoFoto = Path.Combine("fotos", nomeArquivo).Replace("\\", "/");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro no upload: " + ex.Message);
            }

            var novoFuncionario = new Funcionario
            {
                Nome = dto.Nome,
                Rg = dto.Rg,
                DepartamentoId = dto.DepartamentoId,
                Foto = caminhoFoto
            };

            _context.Funcionarios.Add(novoFuncionario);
            await _context.SaveChangesAsync();

            return novoFuncionario;
        }

        public async Task<Funcionario> EditarFuncionario(Funcionario funcionarioEditado, IFormFile? foto)
{
    
    var funcionario = await _context.Funcionarios.FindAsync(funcionarioEditado.Id);

    if (funcionario == null) throw new Exception("Funcionário não encontrado.");

    
    bool rgExiste = await _context.Funcionarios
        .AnyAsync(user => user.Rg == funcionarioEditado.Rg && user.Id != funcionarioEditado.Id);

    if (rgExiste) throw new Exception("Já existe outro funcionário cadastrado com este RG.");

    
    if (foto != null)
    {
        try
        {
            
            string nomeArquivo = Guid.NewGuid().ToString() + Path.GetExtension(foto.FileName);
            string caminhoPasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/fotos");

            if (!Directory.Exists(caminhoPasta))
            {
                Directory.CreateDirectory(caminhoPasta);
            }

            string caminhoCompleto = Path.Combine(caminhoPasta, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await foto.CopyToAsync(stream);
            }

            
            funcionario.Foto = Path.Combine("fotos", nomeArquivo).Replace("\\", "/");
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao atualizar a foto: " + ex.Message);
        }
    }

    
    funcionario.Nome = funcionarioEditado.Nome;
    funcionario.Rg = funcionarioEditado.Rg;
    funcionario.DepartamentoId = funcionarioEditado.DepartamentoId;

    _context.Funcionarios.Update(funcionario);
    await _context.SaveChangesAsync();

    return funcionario;
}

        public async Task<bool> ExcluirFuncionario(int id)
        {
            var funcBanco = await _context.Funcionarios.FindAsync(id);
            if (funcBanco == null) return false;

            _context.Funcionarios.Remove(funcBanco);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}