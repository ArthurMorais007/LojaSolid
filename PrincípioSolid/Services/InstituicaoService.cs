using System.Text.Json;
using PrincípioSolid.Models;

namespace PrincípioSolid.Services
{
    public class InstituicaoService : IInstituicaoService
    {
        private readonly IPoliticaVinculacaoDepartamento _politica;
        private readonly string _caminhoArquivo = Path.Combine(AppContext.BaseDirectory, "departamentos.json");
        private InstituicaoDepartamentoViewModel _estadoAtual;

        public InstituicaoService(IPoliticaVinculacaoDepartamento politica)
        {
            _politica = politica;
            _estadoAtual = CarregarOuInicializar();
        }

        public InstituicaoDepartamentoViewModel ObterEstadoAtual()
        {
            return _estadoAtual;
        }

        public InstituicaoDepartamentoViewModel AdicionarDepartamento(
            string instituicao,
            string nomeDepartamento,
            string local,
            int vagas,
            List<DepartamentoItem>? departamentosAtuais)
        {
            var instituicaoLimpa = instituicao?.Trim() ?? string.Empty;

            var novoDept = new DepartamentoItem
            {
                NomeDepartamento = nomeDepartamento?.Trim() ?? string.Empty,
                Local = string.IsNullOrWhiteSpace(local) ? "Não informado" : local.Trim(),
                Vagas = vagas
            };

            _politica.Validar(instituicaoLimpa, novoDept, _estadoAtual.Departamentos);

            _estadoAtual.NomeInstituicao = instituicaoLimpa;
            _estadoAtual.Departamentos.Add(novoDept);

            SalvarNoArquivo();

            return _estadoAtual;
        }

        private InstituicaoDepartamentoViewModel CarregarOuInicializar()
        {
            if (File.Exists(_caminhoArquivo))
            {
                var json = File.ReadAllText(_caminhoArquivo);
                var carregado = JsonSerializer.Deserialize<InstituicaoDepartamentoViewModel>(json);
                if (carregado != null)
                {
                    carregado.Departamentos ??= new List<DepartamentoItem>();
                    return carregado;
                }
            }

            var inicial = new InstituicaoDepartamentoViewModel
            {
                NomeInstituicao = "UGB - Centro Universitário",
                Departamentos = new List<DepartamentoItem>
                {
                    new() { NomeDepartamento = "Computação e Sistemas", Local = "Barra Piraí", Vagas = 40 }
                }
            };

            SalvarEstado(inicial);
            return inicial;
        }

        private void SalvarNoArquivo()
        {
            SalvarEstado(_estadoAtual);
        }

        private void SalvarEstado(InstituicaoDepartamentoViewModel estado)
        {
            var opcoes = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(estado, opcoes);
            File.WriteAllText(_caminhoArquivo, json);
        }
    }

    public class PoliticaDepartamentoPadrao : IPoliticaVinculacaoDepartamento
    {
        public void Validar(string instituicao, DepartamentoItem departamento, IReadOnlyList<DepartamentoItem> existentes)
        {
            if (string.IsNullOrWhiteSpace(instituicao))
                throw new ArgumentException("Informe o nome da instituição.");

            if (string.IsNullOrWhiteSpace(departamento.NomeDepartamento))
                throw new ArgumentException("Informe o nome do departamento.");

            if (departamento.Vagas <= 0)
                throw new ArgumentException("A quantidade de vagas deve ser maior que zero.");
        }
    }
}