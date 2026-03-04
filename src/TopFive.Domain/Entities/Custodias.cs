namespace TopFive.Domain.Entities
{
    public class Custodias
    {
        public long Id { get; set; }

        public long ContaGraficaId { get; set; }
        public ContasGraficas ContaGrafica { get; set; } = default!;

        public string Ticker { get; set; } = default!;
        public int Quantidade { get; set; }
        public decimal PrecoMedio { get; set; }
        public DateTime DataUltimaAtualizacao { get; set; }

        // 1:N (distribuições apontam para uma custódia “filhote”)
        public ICollection<Distribuicoes> Distribuicoes { get; set; } = new List<Distribuicoes>();
    }
}
