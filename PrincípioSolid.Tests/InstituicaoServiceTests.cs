using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;
using PrincípioSolid.Repositories;
using PrincípioSolid.Services;
using PrincípioSolid.Validators;
using PrincípioSolid.ViewModels;

namespace PrincípioSolid.Tests;

[TestClass]
public sealed class InstituicaoServiceTests
{
    private static InstituicaoService CriarService()
    {
        var repo = new RepositorioEmMemoria<Departamento>(d => d.DepartamentoID, "departamento");
        IValidador<Departamento> validador = new ValidadorAgregado<Departamento>(
        [
            new NomeDepartamentoObrigatorioRule(),
            new VagasValidasRule()
        ]);

        return new InstituicaoService(repo, validador);
    }

    [TestMethod]
    public async Task AdicionarDepartamento_DadosValidos_DeveSalvarEAtualizarLista()
    {
        InstituicaoService service = CriarService();

        Resultado<InstituicaoDepartamentoViewModel> resultado = await service.AdicionarDepartamentoAsync(
            "UGB - Centro Universitário",
            "Engenharia de Software",
            "Volta Redonda",
            35);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsNotNull(resultado.Valor);
        Assert.AreEqual(1, resultado.Valor.Departamentos.Count);
        Assert.AreEqual("Engenharia de Software", resultado.Valor.Departamentos[0].NomeDepartamento);
    }

    [TestMethod]
    public async Task AdicionarDepartamento_NomeVazio_DeveFalharValidacao()
    {
        InstituicaoService service = CriarService();

        Resultado<InstituicaoDepartamentoViewModel> resultado = await service.AdicionarDepartamentoAsync(
            "UGB - Centro Universitário",
            "   ",
            "Volta Redonda",
            30);

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsTrue(resultado.Erros.Count > 0);
    }

    [TestMethod]
    public async Task AdicionarDepartamento_VagasInvalidas_DeveFalharValidacao()
    {
        InstituicaoService service = CriarService();

        Resultado<InstituicaoDepartamentoViewModel> resultado = await service.AdicionarDepartamentoAsync(
            "UGB - Centro Universitário",
            "Sistemas de Informação",
            "Volta Redonda",
            0);

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsTrue(resultado.Erros.Count > 0);
    }
}