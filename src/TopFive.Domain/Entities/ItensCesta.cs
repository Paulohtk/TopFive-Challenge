namespace TopFive.Domain.Entities
{
    public class ItensCesta
    {
        public long Id { get; set; }

        public long CestaId { get; set; }
        public CestasRecomendacao Cesta { get; set; } = default!;

        public string Ticker { get; set; } = default!;
        public decimal Percentual { get; set; }
    }
}
