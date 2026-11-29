using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;

namespace PrincípioSolid.Services;

public class CheckoutService
{
    private readonly IDescontoRule _descontoRule;

    public CheckoutService(IDescontoRule descontoRule)
    {
        _descontoRule = descontoRule;
    }

    public CheckoutViewModel FinalizarCompra(string produto, decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor deve ser maior que zero.");

        var valorFinal = _descontoRule.Aplicar(valor);

        return new CheckoutViewModel
        {
            Produto = produto,
            ValorOriginal = valor,
            ValorFinal = valorFinal
        };
    }
}