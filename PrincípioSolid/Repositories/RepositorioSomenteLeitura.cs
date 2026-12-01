using PrincípioSolid.Interfaces;

namespace PrincípioSolid.Repositories;

public sealed class RepositorioSomenteLeitura<T> : ILeituraRepository<T>
    where T : class
{
    private readonly Func<T, long?> _obterId;
    private readonly IReadOnlyList<T> _itens;

    public RepositorioSomenteLeitura(IEnumerable<T> itens, Func<T, long?> obterId)
    {
        ArgumentNullException.ThrowIfNull(itens);
        _obterId = obterId ?? throw new ArgumentNullException(nameof(obterId));
        _itens = itens.ToList().AsReadOnly();
    }

    public Task<IReadOnlyList<T>> ListarAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_itens);
    }

    public Task<T?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_itens.FirstOrDefault(item => _obterId(item) == id));
    }
}