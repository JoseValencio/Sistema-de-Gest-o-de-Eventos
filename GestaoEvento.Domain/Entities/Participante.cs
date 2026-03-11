using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEvento.Domain.Entities
{
    public class Participante
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public Guid EventoId { get; set; }

        public Evento Evento { get; set; }
    }
}
