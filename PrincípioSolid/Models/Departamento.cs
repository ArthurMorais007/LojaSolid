namespace PrincípioSolid.Models;

public sealed class Departamento
{
    public long DepartamentoID { get; set; }

    public required string Nome { get; set; }

    public string Local { get; set; } = string.Empty;

    public int Vagas { get; set; }
}