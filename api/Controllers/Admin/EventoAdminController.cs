using api.DTOs.Paginacao;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "ADMIN")]
    public class EventoAdminController : ControllerBase
    {
        private readonly IEventoAdminService _eventoService;

        public EventoAdminController(IEventoAdminService eventoService)
        {
            _eventoService = eventoService;
        }

        [HttpGet("eventos")]
        public async Task<ActionResult<ResultadoPaginacaoDTO<EventoAdminDTO>>> BuscarTodosEventos(
            [FromQuery] DateTime? inicio = null,
            [FromQuery] DateTime? fim = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
            )
        {

            page = Math.Max(1,page);
            pageSize = Math.Clamp(pageSize, 1, 100);

        

            var eventos = await _eventoService.BuscarTodosEventosAsync(inicio, fim);
            var total = eventos.Count;

            var itens = eventos.OrderBy(e => e.Inicio)
                .Skip((page -1 ) * pageSize)
                .Take(pageSize)
                .ToList();



            return Ok(new ResultadoPaginacaoDTO<EventoAdminDTO>(itens,page, pageSize, total));

        }

        [HttpGet("eventos/{id:int}")]
        public async Task<ActionResult<EventoAdminDTO>> BuscarEventoPorId(int id)
        {
            var evento = await _eventoService.BuscarEventoPorIdAsync(id);
            if (evento == null) return NotFound();
            return Ok(evento);
        }

        [HttpPost("eventos")]
        public async Task<ActionResult<EventoAdminDTO>> CriarEvento([FromBody] EventoAdminDTO evento)
        {
            try
            {
                var criado = await _eventoService.CriarEventoAsync(evento);
                return CreatedAtAction(nameof(BuscarEventoPorId), new { id = criado.Id }, criado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("eventos/{id:int}")]
        public async Task<ActionResult<EventoAdminDTO>> AtualizarEvento(int id, [FromBody] EventoAdminDTO evento)
        {
            try
            {
                var atualizado = await _eventoService.AtualizarEventoAsync(id, evento);
                return Ok(atualizado);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("eventos/{id:int}")]
        public async Task<ActionResult> RemoverEvento(int id)
        {
            var resultado = await _eventoService.RemoverEventoAsync(id);
            if (!resultado) return NotFound();
            return NoContent();
        }
    }
}
