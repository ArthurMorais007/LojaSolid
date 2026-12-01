using PrincípioSolid.ViewModels;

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
            string local,
            int vagas,
            List<DepartamentoItem>? departamentosAtuais);
    }
}