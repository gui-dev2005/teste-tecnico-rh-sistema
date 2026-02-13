using Microsoft.EntityFrameworkCore; 
using sistema_gestao_rh_backend.Models; 

namespace sistema_gestao_rh_backend.Data;


public class AppDbContext : DbContext
{
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Funcionario> Funcionarios { get; set; }
}