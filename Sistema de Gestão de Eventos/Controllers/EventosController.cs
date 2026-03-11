using Microsoft.AspNetCore.Mvc;
using GestaoEvento.Domain.Entities;
using GestaoEvento.Application.Interfaces;
using System.ComponentModel.DataAnnotations;


namespace Sistema_de_Gestão_de_Eventos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly IEventoService _eventoService;

        public EventosController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Evento evento)
        {
            try
            {
                var criado = await _eventoService.CriarEvento(evento);
                return Ok(criado);
            }
            catch (FluentValidation.ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => e.ErrorMessage));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _eventoService.ListarTodos());

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var evento = await _eventoService.ObterPorId(id);
            if (evento == null) return NotFound();
            return Ok(evento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, Evento evento)
        {
            try
            {               
                var sucesso = await _eventoService.AtualizarEvento(id, evento);
               if(sucesso)
                {
                    var eventoAtualizado = await _eventoService.ObterPorId(id);
                    return Ok(eventoAtualizado);
                }
                return NotFound(new { message = "Evento não atualizado!" });

            }
            catch (FluentValidation.ValidationException ex)
            {
                return BadRequest(ex.Errors.Select(e => e.ErrorMessage));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(Guid id)
        {
            var sucesso = await _eventoService.DeletarEvento(id);
            if (sucesso) {
                var eventoDeletado = await _eventoService.ObterPorId(id);
                return Ok(eventoDeletado);
            }
            return NotFound(new { message = "Evento não encontrado!" });
        }
}}
