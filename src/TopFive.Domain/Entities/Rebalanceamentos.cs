using TopFive.Domain.Enums;

namespace TopFive.Domain.Entities
{
    public class Rebalanceamentos
    {
        public long Id { get; set; }

        public long ClienteId { get; set; }
        public Clientes Cliente { get; set; } = default!;

        public TipoRebalanceamento Tipo { get; set; }
        public string TickerVendido { get; set; } = default!;
        public string TickerComprado { get; set; } = default!;
        public decimal ValorVenda { get; set; }
        public DateTime DataRebalanceamento { get; set; }
    }
}
