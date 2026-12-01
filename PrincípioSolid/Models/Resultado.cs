namespace PrincípioSolid.Models;

public sealed class Resultado<T>
{
    private readonly T? _valor;

    private Resultado(bool sucesso, T? valor, IReadOnlyList<string> erros)
    {
        Sucesso = sucesso;
        _valor = valor;
        Erros = erros;
    }

    public bool Sucesso { get; }

    public IReadOnlyList<string> Erros { get; }

    public T Valor => Sucesso && _valor is not null
        ? _valor
        : throw new InvalidOperationException("Não é possível acessar o valor de um resultado com falha.");

    public static Resultado<T> Ok(T valor)
    {
        ArgumentNullException.ThrowIfNull(valor);
        return new Resultado<T>(true, valor, Array.Empty<string>());
    }

    public static Resultado<T> Falha(params string[] erros) =>
        Falha((IEnumerable<string>)erros);

    public static Resultado<T> Falha(IEnumerable<string> erros)
    {
        var lista = erros?
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct()
            .ToArray() ?? Array.Empty<string>();

        if (lista.Length == 0)
        {
            lista = ["Ocorreu uma falha na operação."];
        }

        return new Resultado<T>(false, default, lista);
    }
}