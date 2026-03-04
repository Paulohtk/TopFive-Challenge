using TopFive.Domain.Enums;

namespace TopFive.Domain.Entities
{
    public class OrdensCompra
    {
        public long Id { get; set; }

        public long ContaMasterId { get; set; }
        public ContasGraficas ContaMaster { get; set; } = default!;

        public string Ticker { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public TipoMercado TipoMercado { get; set; }
        public DateTime DataExecucao { get; set; }

        // 1:N
        public ICollection<Distribuicoes> Distribuicoes { get; set; } = new List<Distribuicoes>();
    }
}
