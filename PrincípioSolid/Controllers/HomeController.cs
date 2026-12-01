using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrincípioSolid.Models;
using PrincípioSolid.Services;
using PrincípioSolid.ViewModels;

namespace PrincípioSolid.Controllers;

public sealed class HomeController : Controller
{
    private readonly InstituicaoService _instituicaoService;

    public HomeController(InstituicaoService instituicaoService)
    {
        _instituicaoService = instituicaoService ?? throw new ArgumentNullException(nameof(instituicaoService));
    }

    [HttpGet]
    public IActionResult Index()
    {
        InstituicaoDepartamentoViewModel model = _instituicaoService.ObterEstadoAtual();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        InstituicaoDepartamentoViewModel viewModel,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewModel);

        Resultado<InstituicaoDepartamentoViewModel> resultado =
            await _instituicaoService.AdicionarDepartamentoAsync(
                viewModel.NomeInstituicao,
                viewModel.NomeDepartamento,
                viewModel.LocalDepartamento,
                viewModel.Vagas,
                cancellationToken);

        if (!resultado.Sucesso || resultado.Valor is null)
        {
            ViewBag.Erro = string.Join(" ", resultado.Erros);
            InstituicaoDepartamentoViewModel estadoAtual = _instituicaoService.ObterEstadoAtual();
            estadoAtual.NomeInstituicao = viewModel.NomeInstituicao;
            estadoAtual.NomeDepartamento = viewModel.NomeDepartamento;
            estadoAtual.LocalDepartamento = viewModel.LocalDepartamento;
            estadoAtual.Vagas = viewModel.Vagas;
            return View(estadoAtual);
        }

        return View(resultado.Valor);
    }

    public IActionResult Privacy()
    {
        InstituicaoDepartamentoViewModel model = _instituicaoService.ObterEstadoAtual();
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}