using TopFive.Domain.Enums;

namespace TopFive.Domain.Entities
{
    public class EventosIR
    {
        public long Id { get; set; }

        public long ClienteId { get; set; }
        public Clientes Cliente { get; set; } = default!;

        public TipoEventoIr Tipo { get; set; }
        public decimal ValorBase { get; set; }
        public decimal ValorIR { get; set; }
        public bool PublicadoKafka { get; set; }
        public DateTime DataEvento { get; set; }
    }
}
