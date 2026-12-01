namespace PrincípioSolid.ViewModels
{
    public class DepartamentoItem
    {
        public string NomeDepartamento { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public int Vagas { get; set; }
    }

    public class InstituicaoDepartamentoViewModel
    {
        public string NomeInstituicao { get; set; } = string.Empty;
        public string NomeDepartamento { get; set; } = string.Empty;
        public string LocalDepartamento { get; set; } = string.Empty;
        public int Vagas { get; set; }
        public List<DepartamentoItem> Departamentos { get; set; } = new();
    }
}