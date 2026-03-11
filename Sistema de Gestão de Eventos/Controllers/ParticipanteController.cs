using GestaoEvento.Application.Interfaces;
using GestaoEvento.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sistema_de_Gestão_de_Eventos.DTOs;

namespace Sistema_de_Gestão_de_Eventos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipanteController : ControllerBase
    {
        private readonly IParticipanteService _participanteService;

        public ParticipanteController(IParticipanteService participanteService)
        {
            _participanteService = participanteService;
        }

        [HttpPost("evento/{eventoId}")]
        public async Task<IActionResult> Criar(Guid eventoId, [FromBody] ParticipanteRequest request)
        {
            var participante = new Participante
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome,
                Email = request.Email,
                EventoId = eventoId
            };
            try
            {
                var criarParticipante = await _participanteService.CriarParticipante(eventoId, participante);
                return Ok(criarParticipante);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("evento/{eventoId}")]
        public async Task<IActionResult> Listar(Guid eventoId)
        { 
            var participantes = await _participanteService.ListarParticipantes(eventoId);
            return Ok(participantes);
        }
    } 
}
