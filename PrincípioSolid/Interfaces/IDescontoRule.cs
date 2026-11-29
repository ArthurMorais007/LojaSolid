namespace PrincípioSolid.Interfaces;

public interface IDescontoRule
{
    decimal Aplicar(decimal valor);
}

public class DescontoDezPorCento : IDescontoRule
{
    public decimal Aplicar(decimal valor) => valor * 0.90m;
}

public class SemDesconto : IDescontoRule
{
    public decimal Aplicar(decimal valor) => valor;
}