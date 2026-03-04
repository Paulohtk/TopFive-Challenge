using TopFive.Domain.Enums;

namespace TopFive.Domain.Entities
{
    public class ContasGraficas
    {
        public long Id { get; set; }

        public long? ClienteId { get; set; } // MASTER pode ser null
        public Clientes? Cliente { get; set; }

        public string NumeroConta { get; set; } = default!;
        public TipoContaGrafica Tipo { get; set; }
        public DateTime DataCriacao { get; set; }

        // 1:N
        public ICollection<Custodias> Custodias { get; set; } = new List<Custodias>();

        // 1:N (ordens se for MASTER)
        public ICollection<OrdensCompra> OrdensCompra { get; set; } = new List<OrdensCompra>();
    }
}
