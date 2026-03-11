using GestaoEvento.Application.Interfaces;
using GestaoEvento.Domain.Entities;
using GestaoEvento.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEvento.Application.Services
{
    public class ParticipanteService : IParticipanteService
    {
        private readonly IParticipanteRepository _repository;
        public ParticipanteService(IParticipanteRepository repository)
        {
            _repository = repository;
        }

        public async Task<Participante> CriarParticipante(Guid eventoId, Participante participante)
        {
            await _repository.AddAsync(participante);
            return participante;
        }
        public async Task<IEnumerable<Participante>> ListarParticipantes(Guid eventoId)
            => await _repository.GetAllAsync(eventoId);
        public async Task<Participante?> ObterPorId(Guid id)
            => await _repository.GetByIdAsync(id);
        public async Task<bool> AtualizarParticipante(Guid id, Participante participanteAtualizado)
        {
            var participanteExistente = await _repository.GetByIdAsync(id);
            if (participanteExistente == null) return false;
            participanteExistente.Nome = participanteAtualizado.Nome;
            participanteExistente.Email = participanteAtualizado.Email;

            await _repository.UpdateAsync(participanteExistente);
            return true;
        }
        public async Task<bool> DeletarParticipante(Guid id)
        {
            var participanteExistente = await _repository.GetByIdAsync(id);
            if (participanteExistente == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
