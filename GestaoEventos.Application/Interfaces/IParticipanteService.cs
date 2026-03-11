using GestaoEvento.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEvento.Application.Interfaces
{
    public interface IParticipanteService
    {
            Task<IEnumerable<Participante>> ListarParticipantes(Guid eventoId);
            Task<Participante> CriarParticipante(Guid eventoId, Participante participante);
            Task<Participante> ObterPorId(Guid id);
            Task<bool> AtualizarParticipante(Guid id, Participante participanteAtualizado);
            Task<bool> DeletarParticipante(Guid id);
    }
}
