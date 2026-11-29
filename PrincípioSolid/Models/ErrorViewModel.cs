namespace PrincípioSolid.Models;

public class CheckoutViewModel
{
    public string Produto { get; set; } = string.Empty;
    public decimal ValorOriginal { get; set; }
    public decimal ValorFinal { get; set; }
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}