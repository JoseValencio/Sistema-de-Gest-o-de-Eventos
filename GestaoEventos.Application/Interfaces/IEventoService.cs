using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestaoEvento.Domain.Entities;

namespace GestaoEvento.Application.Interfaces
{
    public interface IEventoService
    {
        Task<IEnumerable<Evento>> ListarTodos();
        Task<Evento> CriarEvento(Evento evento);
        Task<Evento> ObterPorId(Guid id);
        Task<bool> AtualizarEvento(Guid id, Evento eventoAtualizado);
        Task<bool> DeletarEvento(Guid id);
        Task<bool> InscreverParticipante(Guid eventoId, Participante participante);
    }
}
