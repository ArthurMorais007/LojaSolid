namespace PrincípioSolid.Interfaces;

public interface IRegraValidacao<in T>
{
    Task<IReadOnlyList<string>> ValidarAsync(
        T entidade,
        long? idIgnoradoNaEdicao = null,
        CancellationToken cancellationToken = default);
}