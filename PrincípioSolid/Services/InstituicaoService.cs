using PrincípioSolid.Models;

namespace PrincípioSolid.Services
{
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

    public class InstituicaoService : IInstituicaoService
    {
        private readonly IPoliticaVinculacaoDepartamento _politica;

        public InstituicaoService(IPoliticaVinculacaoDepartamento politica)
        {
            _politica = politica;
        }

        public InstituicaoDepartamentoViewModel ObterEstadoAtual()
        {
            return new InstituicaoDepartamentoViewModel
            {
                NomeInstituicao = "UGB - Centro Universitário",
                Departamentos = new List<DepartamentoItem>
                {
                    new() { NomeDepartamento = "Computação e Sistemas", Sigla = "COMP", Vagas = 40 }
                }
            };
        }

        public InstituicaoDepartamentoViewModel AdicionarDepartamento(
            string instituicao,
            string nomeDepartamento,
            string sigla,
            int vagas,
            List<DepartamentoItem>? departamentosAtuais)
        {
            var lista = departamentosAtuais ?? new List<DepartamentoItem>();
            var novoDept = new DepartamentoItem
            {
                NomeDepartamento = nomeDepartamento.Trim(),
                Sigla = string.IsNullOrWhiteSpace(sigla) ? "DEPT" : sigla.Trim().ToUpper(),
                Vagas = vagas
            };

            _politica.Validar(instituicao, novoDept, lista);
            lista.Add(novoDept);

            return new InstituicaoDepartamentoViewModel
            {
                NomeInstituicao = instituicao.Trim(),
                Departamentos = lista
            };
        }
    }
}