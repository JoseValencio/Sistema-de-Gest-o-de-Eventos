using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEvento.Domain.Entities
{
    public class Evento
    {
       public Guid Id { get; set; }
       public string Nome { get; set; } = string.Empty;
       public string Descricao { get; set; } = string.Empty;
       public DateTime Data { get; set; }
       public int VagasTotais { get; set; }
       public int VagasDisponiveis { get; set; }
       public decimal Preco { get; set; }
       public string Local { get; set; } = string.Empty;
       public int CapacidadeMaxima { get; set; }

        // Método para verificar se há vagas disponíveis
        public bool PossuiVagas() => VagasDisponiveis > 0;
        public ICollection<Participante> Participantes { get; set; } = new List<Participante>();

    }
}
