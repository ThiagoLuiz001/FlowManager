
namespace Mapper.Domain.Models.Entities
{
    public class Enterprise : BaseDb
    {
        /// <summary>
        /// Razão Social da Empresa
        /// </summary>
        public string CorpReason { get; set; } = string.Empty;
        /// <summary>
        /// Nome Fantasia da Empresa
        /// </summary>
        public string TradeName { get; set; } = string.Empty;
        public string CNPJ { get; set; } = string.Empty;
        /// <summary>
        /// Endereço da Empresa
        /// </summary>
        public int CEP{ get; set; }
        public string Street { get; set; } = string.Empty;
        public int Number { get; set; }
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public List<Department> Departments { get; set; } = new();
    }
}
