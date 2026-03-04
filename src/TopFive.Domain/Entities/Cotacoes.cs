namespace TopFive.Domain.Entities
{
    public class Cotacoes
    {
        public long Id { get; set; }
        public DateTime DataPregao { get; set; } // DATE no MySQL (mapeia ok)
        public string Ticker { get; set; } = default!;
        public decimal PrecoAbertura { get; set; }
        public decimal PrecoFechamento { get; set; }
        public decimal PrecoMaximo { get; set; }
        public decimal PrecoMinimo { get; set; }
    }
}
