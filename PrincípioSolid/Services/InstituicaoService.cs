using PrincípioSolid.Interfaces;
using PrincípioSolid.Models;
using PrincípioSolid.ViewModels;

namespace PrincípioSolid.Services;

public sealed class InstituicaoService
{
    private readonly IRepositorio<Departamento> _departamentoRepo;
    private readonly IValidador<Departamento> _validador;
    private readonly InstituicaoDepartamentoViewModel _estadoAtual;

    public InstituicaoService(
        IRepositorio<Departamento> departamentoRepo,
        IValidador<Departamento> validador)
    {
        _departamentoRepo = departamentoRepo ?? throw new ArgumentNullException(nameof(departamentoRepo));
        _validador = validador ?? throw new ArgumentNullException(nameof(validador));

        IReadOnlyList<Departamento> salvos = _departamentoRepo.ListarAsync().GetAwaiter().GetResult();

        var itens = salvos.Select(d => new DepartamentoItem
        {
            NomeDepartamento = d.Nome,
            Local = d.Local,
            Vagas = d.Vagas
        }).ToList();

        _estadoAtual = new InstituicaoDepartamentoViewModel
        {
            NomeInstituicao = "UGB - Centro Universitário",
            Departamentos = itens
        };
    }

    public InstituicaoDepartamentoViewModel ObterEstadoAtual()
    {
        return _estadoAtual;
    }

    public async Task<Resultado<InstituicaoDepartamentoViewModel>> AdicionarDepartamentoAsync(
        string instituicao,
        string nomeDepartamento,
        string local,
        int vagas,
        CancellationToken cancellationToken = default)
    {
        string instituicaoLimpa = instituicao?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(instituicaoLimpa))
        {
            return Resultado<InstituicaoDepartamentoViewModel>.Falha("Informe o nome da instituição.");
        }

        var departamentoEntidade = new Departamento
        {
            Nome = nomeDepartamento?.Trim() ?? string.Empty,
            Local = string.IsNullOrWhiteSpace(local) ? "Não informado" : local.Trim(),
            Vagas = vagas
        };

        Resultado<Departamento> validacao = await _validador.ValidarAsync(
            departamentoEntidade,
            idIgnoradoNaEdicao: null,
            cancellationToken);

        if (!validacao.Sucesso)
        {
            return Resultado<InstituicaoDepartamentoViewModel>.Falha(validacao.Erros);
        }

        IReadOnlyList<Departamento> existentes = await _departamentoRepo.ListarAsync(cancellationToken);
        departamentoEntidade.DepartamentoID = existentes.Count == 0
            ? 1L
            : existentes.Max(d => d.DepartamentoID) + 1L;

        Resultado<Departamento> salvo = await _departamentoRepo.AdicionarAsync(
            departamentoEntidade,
            cancellationToken);

        if (!salvo.Sucesso)
        {
            return Resultado<InstituicaoDepartamentoViewModel>.Falha(salvo.Erros);
        }

        _estadoAtual.NomeInstituicao = instituicaoLimpa;
        _estadoAtual.Departamentos.Add(new DepartamentoItem
        {
            NomeDepartamento = departamentoEntidade.Nome,
            Local = departamentoEntidade.Local,
            Vagas = departamentoEntidade.Vagas
        });

        return Resultado<InstituicaoDepartamentoViewModel>.Ok(_estadoAtual);
    }
}