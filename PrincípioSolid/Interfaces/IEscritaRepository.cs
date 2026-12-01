using PrincípioSolid.Models;

namespace PrincípioSolid.Interfaces;

public interface IEscritaRepository<T>
{
    Task<Resultado<T>> AdicionarAsync(T entidade, CancellationToken cancellationToken = default);

    Task<Resultado<T>> AtualizarAsync(T entidade, CancellationToken cancellationToken = default);

    Task<Resultado<bool>> ExcluirAsync(long id, CancellationToken cancellationToken = default);
}