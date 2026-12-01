using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Validators;

public sealed class VagasValidasRule : IRegraValidacao<Departamento>
{
    public Task<IReadOnlyList<string>> ValidarAsync(
        Departamento entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default)
    {
        if (entidade.Vagas <= 0)
        {
            return Task.FromResult<IReadOnlyList<string>>(
                ["A quantidade de vagas deve ser maior que zero."]);
        }

        return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
    }
}