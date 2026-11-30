using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PrincípioSolid.Models;
using PrincípioSolid.Services;


namespace PrincípioSolid.Controllers
{
    public class HomeController : Controller
    {
        private readonly IInstituicaoService _instituicaoService;

        public HomeController(IInstituicaoService instituicaoService)
        {
            _instituicaoService = instituicaoService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = _instituicaoService.ObterEstadoAtual();
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(
            string nomeInstituicao,
            string nomeDepartamento,
            string localDepartamento,
            int vagas,
            string? departamentosJson)
        {
            var existentes = string.IsNullOrWhiteSpace(departamentosJson)
                ? new List<DepartamentoItem>()
                : JsonSerializer.Deserialize<List<DepartamentoItem>>(departamentosJson) ?? new List<DepartamentoItem>();

            try
            {
                var atualizado = _instituicaoService.AdicionarDepartamento(
                    nomeInstituicao,
                    nomeDepartamento,
                    localDepartamento,
                    vagas,
                    existentes);

                return View(atualizado);
            }
            catch (ArgumentException ex)
            {
                ViewBag.Erro = ex.Message;
                return View(new InstituicaoDepartamentoViewModel
                {
                    NomeInstituicao = nomeInstituicao,
                    NomeDepartamento = nomeDepartamento,
                    LocalDepartamento = localDepartamento,
                    Vagas = vagas,
                    Departamentos = existentes
                });
            }
        }

        public IActionResult Privacy()
        {
            var model = _instituicaoService.ObterEstadoAtual();
            return View(model);
        }
    }
}