namespace TopFive.Domain.Entities
{
    public class Distribuicoes
    {
        public long Id { get; set; }

        public long OrdemCompraId { get; set; }
        public OrdensCompra OrdemCompra { get; set; } = default!;

        public long CustodiaFilhoteId { get; set; }
        public Custodias CustodiaFilhote { get; set; } = default!;

        public string Ticker { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public DateTime DataDistribuicao { get; set; }
    }
}
