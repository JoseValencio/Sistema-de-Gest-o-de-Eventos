using GestaoEvento.Application.Interfaces;
using GestaoEvento.Domain.Entities;
using GestaoEvento.Domain.Interfaces;
using GestaoEvento.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoEvento.Infrastructure.Repositories
{
    public class ParticipanteRepository : IParticipanteRepository
    {
        private readonly ApplicationDbContext _context;
        public ParticipanteRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task AddAsync(Participante participante)
        {
            return Task.Run(() =>
            {
                _context.Participantes.Add(participante);
                _context.SaveChanges();
            });
        }

        public Task DeleteAsync(Guid id)
        {
           return Task.Run(() =>
            {
                var participante = _context.Participantes.Find(id);
                if (participante != null)
                {
                    _context.Participantes.Remove(participante);
                    _context.SaveChanges();
                }
            });
        }

        public Task<IEnumerable<Participante>> GetAllAsync(Guid eventoId)
        {
           return Task.Run(() =>
            {
                return _context.Participantes.Where(p => p.EventoId == eventoId).AsEnumerable();
            });
        }

        public Task<Participante?> GetByIdAsync(Guid id)
        {
            return Task.Run(() =>
            {
                return _context.Participantes.Find(id);
            });
        }

        public Task UpdateAsync(Participante participante)
        {
           return Task.Run(() =>
            {
                _context.Participantes.Update(participante);
                _context.SaveChanges();
             });
        }
    }
}
