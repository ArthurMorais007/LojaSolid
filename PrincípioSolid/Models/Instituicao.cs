namespace PrincípioSolid.Models;

public sealed class Instituicao
{
    public long? InstituicaoID { get; set; }

    public required string Nome { get; set; }

    public required string Endereco { get; set; }
}