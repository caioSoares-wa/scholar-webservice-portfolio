using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "ADMIN")]
    public class PresencaAdminController : ControllerBase
    {
        private readonly IPresencaAdminService _presencaService;

        public PresencaAdminController(IPresencaAdminService presencaService)
        {
            _presencaService = presencaService;
        }

        [HttpGet("presenca")]
        public async Task<ActionResult<List<PresencaAlunoDTO>>> BuscarPresencaTodos(
            [FromQuery] DateTime? data = null)
        {
            var presencas = await _presencaService.BuscarPresencaTodosAsync(data);
            return Ok(presencas);
        }

        [HttpPost("presenca")]
        public async Task<ActionResult<PresencaAlunoDTO>> MarcarPresenca([FromBody] PresencaAlunoDTO presenca)
        {
            try
            {
                var marcada = await _presencaService.MarcarPresencaAsync(presenca);
                return Ok(marcada);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("presenca/{id:int}")]
        public async Task<ActionResult<PresencaAlunoDTO>> AtualizarPresenca(int id, [FromBody] bool presente)
        {
            try
            {
                var atualizada = await _presencaService.AtualizarPresencaAsync(id, presente);
                return Ok(atualizada);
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
    }
}
