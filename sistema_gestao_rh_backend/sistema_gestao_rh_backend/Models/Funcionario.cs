using System.Text.Json.Serialization;

namespace sistema_gestao_rh_backend.Models;

public class Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Rg { get; set; } = string.Empty;
    public string Foto { get; set; } = string.Empty;
    public int DepartamentoId { get; set; }

    [JsonIgnore]
    public Departamento? Departamento { get; set; }
}