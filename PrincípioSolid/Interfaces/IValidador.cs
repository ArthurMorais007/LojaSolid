using PrincípioSolid.Models;

namespace PrincípioSolid.Interfaces;

public interface IValidador<T>
{
    Task<Resultado<T>> ValidarAsync(
        T entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default);
}