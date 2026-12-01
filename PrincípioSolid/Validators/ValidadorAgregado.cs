using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Validators;

public sealed class ValidadorAgregado<T> : IValidador<T>
{
    private readonly IEnumerable<IRegraValidacao<T>> _regras;

    public ValidadorAgregado(IEnumerable<IRegraValidacao<T>> regras)
    {
        _regras = regras ?? throw new ArgumentNullException(nameof(regras));
    }

    public async Task<Resultado<T>> ValidarAsync(
        T entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entidade);

        var erros = new List<string>();

        foreach (IRegraValidacao<T> regra in _regras)
        {
            IReadOnlyList<string> errosDaRegra = await regra.ValidarAsync(
                entidade,
                idIgnoradoNaEdicao,
                cancellationToken);

            erros.AddRange(errosDaRegra);
        }

        return erros.Count == 0
            ? Resultado<T>.Ok(entidade)
            : Resultado<T>.Falha(erros);
    }
}