namespace PrincípioSolid.Models
{
    public class DepartamentoItem
    {
        public string NomeDepartamento { get; set; } = string.Empty;
        public string Sigla { get; set; } = string.Empty;
        public int Vagas { get; set; }
    }

    public class InstituicaoDepartamentoViewModel
    {
        public string NomeInstituicao { get; set; } = string.Empty;
        public string NomeDepartamento { get; set; } = string.Empty;
        public string SiglaDepartamento { get; set; } = string.Empty;
        public int Vagas { get; set; }
        public List<DepartamentoItem> Departamentos { get; set; } = new();
    }
}