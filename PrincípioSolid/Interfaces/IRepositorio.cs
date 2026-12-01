namespace PrincípioSolid.Interfaces;

public interface IRepositorio<T> : ILeituraRepository<T>, IEscritaRepository<T>
{
}