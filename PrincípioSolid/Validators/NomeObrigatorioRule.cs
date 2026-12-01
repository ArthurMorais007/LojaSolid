using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Validators;

public sealed class NomeInstituicaoObrigatorioRule : IRegraValidacao<Instituicao>
{
    public Task<IReadOnlyList<string>> ValidarAsync(
        Instituicao entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entidade.Nome))
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["O nome da instituição é obrigatório."]);
        }

        string nomeLimpo = entidade.Nome.Trim();
        if (nomeLimpo.Length < 2 || nomeLimpo.Length > 120)
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["O nome da instituição deve ter entre 2 e 120 caracteres."]);
        }

        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}

public sealed class NomeDepartamentoObrigatorioRule : IRegraValidacao<Departamento>
{
    public Task<IReadOnlyList<string>> ValidarAsync(
        Departamento entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entidade.Nome))
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["O nome do departamento é obrigatório."]);
        }

        string nomeLimpo = entidade.Nome.Trim();
        if (nomeLimpo.Length < 2 || nomeLimpo.Length > 100)
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["O nome do departamento deve ter entre 2 e 100 caracteres."]);
        }

        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}