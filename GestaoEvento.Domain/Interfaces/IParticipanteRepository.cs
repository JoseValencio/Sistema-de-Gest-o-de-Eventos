using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestaoEvento.Domain.Entities;

namespace GestaoEvento.Domain.Interfaces
{
    public interface IParticipanteRepository
    {
            Task<IEnumerable<Participante>> GetAllAsync(Guid eventoId);
            Task<Participante?> GetByIdAsync(Guid id);
            Task AddAsync(Participante participante);
            Task UpdateAsync(Participante participante);
            Task DeleteAsync(Guid id);
    }
}
