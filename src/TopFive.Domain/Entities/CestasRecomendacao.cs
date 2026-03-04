namespace TopFive.Domain.Entities
{
    public class CestasRecomendacao
    {
        public long Id { get; set; }
        public string Nome { get; set; } = default!;
        public bool Ativa { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataDesativacao { get; set; }

        public ICollection<ItensCesta> ItensCesta { get; set; } = new List<ItensCesta>();
    }
}
