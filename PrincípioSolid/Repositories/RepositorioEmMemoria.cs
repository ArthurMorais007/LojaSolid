using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Repositories;

public sealed class RepositorioEmMemoria<T> : IRepositorio<T>
    where T : class
{
    private readonly List<T> _itens = [];
    private readonly Func<T, long?> _obterId;
    private readonly string _nomeEntidade;

    public RepositorioEmMemoria(Func<T, long?> obterId, string nomeEntidade = "registro")
    {
        _obterId = obterId ?? throw new ArgumentNullException(nameof(obterId));
        _nomeEntidade = string.IsNullOrWhiteSpace(nomeEntidade) ? "registro" : nomeEntidade;
    }

    public Task<IReadOnlyList<T>> ListarAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IReadOnlyList<T>>(_itens.ToList().AsReadOnly());
    }

    public Task<T?> ObterPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_itens.FirstOrDefault(item => _obterId(item) == id));
    }

    public Task<Resultado<T>> AdicionarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(entidade);

        _itens.Add(entidade);
        return Task.FromResult(Resultado<T>.Ok(entidade));
    }

    public Task<Resultado<T>> AtualizarAsync(T entidade, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(entidade);

        long? id = _obterId(entidade);
        if (!id.HasValue)
        {
            return Task.FromResult(Resultado<T>.Falha($"Identificador de {_nomeEntidade} não informado."));
        }

        int indice = _itens.FindIndex(item => _obterId(item) == id.Value);
        if (indice < 0)
        {
            return Task.FromResult(Resultado<T>.Falha($"{char.ToUpper(_nomeEntidade[0])}{_nomeEntidade[1..]} com ID {id.Value} não encontrado."));
        }

        _itens[indice] = entidade;
        return Task.FromResult(Resultado<T>.Ok(entidade));
    }

    public Task<Resultado<bool>> ExcluirAsync(long id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        int indice = _itens.FindIndex(item => _obterId(item) == id);
        if (indice < 0)
        {
            return Task.FromResult(Resultado<bool>.Falha($"{char.ToUpper(_nomeEntidade[0])}{_nomeEntidade[1..]} com ID {id} não encontrado."));
        }

        _itens.RemoveAt(indice);
        return Task.FromResult(Resultado<bool>.Ok(true));
    }
}