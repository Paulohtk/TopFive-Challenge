using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopFive.Domain.Entities
{
    public class Clientes
    {
        public long Id { get; set; }
        public string Nome { get; set; } = default!;
        public string CPF { get; set; } = default!;
        public string Email { get; set; } = default!;
        public decimal ValorMensal { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataAdesao { get; set; }

        // 1:1
        public ContasGraficas? ContaGraficaFilhote { get; set; }

        // 1:N
        public ICollection<EventosIR> EventosIR { get; set; } = new List<EventosIR>();
        public ICollection<Rebalanceamentos> Rebalanceamentos { get; set; } = new List<Rebalanceamentos>();
    }
}
