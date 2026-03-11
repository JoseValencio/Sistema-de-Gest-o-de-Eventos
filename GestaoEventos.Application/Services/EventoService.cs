using FluentValidation;
using GestaoEvento.Application.Interfaces;
using GestaoEvento.Domain.Entities;
using GestaoEvento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoEvento.Application.Services
{
    public class EventoService : IEventoService
    {
        private readonly IEventoRepository _repository;
        private readonly IValidator<Evento> _validator;

        public EventoService(IEventoRepository repository, IValidator<Evento> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<Evento> CriarEvento(Evento evento)
        {
            // Validação antes de chegar no banco
            var result = await _validator.ValidateAsync(evento);
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }

            await _repository.AddAsync(evento);
            return evento;
        }

        public async Task<IEnumerable<Evento>> ListarTodos()
            => await _repository.GetAllAsync();
        public async Task<Evento?> ObterPorId(Guid id)
            => await _repository.GetByIdAsync(id);

        public async Task<bool> AtualizarEvento(Guid id, Evento eventoAtualizado)
        {
            var eventoExistente = await _repository.GetByIdAsync(id);
            if (eventoExistente == null) return false;

            //validação
            var result = await _validator.ValidateAsync(eventoAtualizado);
            if (!result.IsValid) throw new FluentValidation.ValidationException(result.Errors);

            //Atualiza os campos
            eventoExistente.Nome = eventoAtualizado.Nome;
            eventoExistente.Descricao = eventoAtualizado.Descricao;
            eventoExistente.Data = eventoAtualizado.Data;
            eventoExistente.VagasTotais = eventoAtualizado.VagasTotais;
            eventoExistente.VagasDisponiveis = eventoAtualizado.VagasDisponiveis;
            eventoExistente.Preco = eventoAtualizado.Preco;
            eventoExistente.Local = eventoAtualizado.Local;
            eventoExistente.CapacidadeMaxima = eventoAtualizado.CapacidadeMaxima;

            await _repository.UpdateAsync(eventoExistente);
            return true;

        }

        public async Task<bool> DeletarEvento(Guid id)
        {
            var eventoExistente = await _repository.GetByIdAsync(id);
            if (eventoExistente == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<bool> InscreverParticipante(Guid eventoId, Participante participante)
        {
            var evento = await _repository.GetByIdAsync(eventoId);
            if (evento == null) return false;

            var inscritosAtuais = evento.Participantes.Count;

            if (inscritosAtuais >= evento.CapacidadeMaxima)
            { 
              throw new Exception("Capacidade máxima atingida. Não é possível inscrever mais participantes.");
            }

            participante.EventoId = eventoId;  
            evento.Participantes.Add(participante);

            await _repository.UpdateAsync(evento);
            return true;
        }
    }
}
