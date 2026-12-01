using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Validators;

public sealed class EnderecoObrigatorioRule : IRegraValidacao<Instituicao>
{
    public Task<IReadOnlyList<string>> ValidarAsync(
        Instituicao entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entidade.Endereco))
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["O endereço da instituição é obrigatório."]);
        }

        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}