using PrincípioSolid.Models;

namespace PrincípioSolid.Services
{
    public interface IPoliticaVinculacaoDepartamento
    {
        void Validar(string instituicao, DepartamentoItem departamento, IReadOnlyList<DepartamentoItem> existentes);
    }

    public interface IInstituicaoService
    {
        InstituicaoDepartamentoViewModel ObterEstadoAtual();
        InstituicaoDepartamentoViewModel AdicionarDepartamento(
            string instituicao,
            string nomeDepartamento,
            string sigla,
            int vagas,
            List<DepartamentoItem>? departamentosAtuais);
    }
}