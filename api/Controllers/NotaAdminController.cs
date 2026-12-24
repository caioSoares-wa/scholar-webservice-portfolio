using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "ADMIN")]
    public class NotaAdminController : ControllerBase
    {
        private readonly INotaAdminService _notaService;

        public NotaAdminController(INotaAdminService notaService)
        {
            _notaService = notaService;
        }

        [HttpGet("notas")]
        public async Task<ActionResult<List<AlunoComNotasDTO>>> BuscarNotasTodosAlunos()
        {
            var notas = await _notaService.BuscarNotasTodosAlunosAsync();
            return Ok(notas);
        }

        [HttpGet("notas/aluno/{alunoId:int}")]
        public async Task<ActionResult<List<NotaAdminDTO>>> BuscarNotasAluno(int alunoId)
        {
            var notas = await _notaService.BuscarNotasAlunoAsync(alunoId);
            return Ok(notas);
        }

        [HttpPost("notas")]
        public async Task<ActionResult<NotaAdminDTO>> CriarNota([FromBody] NotaAdminDTO nota)
        {
            try
            {
                var criada = await _notaService.CriarNotaAsync(nota);
                return CreatedAtAction(nameof(BuscarNotasAluno), new { alunoId = nota.AlunoId }, criada);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("notas/{id:int}")]
        public async Task<ActionResult<NotaAdminDTO>> AtualizarNota(int id, [FromBody] NotaAdminDTO nota)
        {
            try
            {
                var atualizada = await _notaService.AtualizarNotaAsync(id, nota);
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

        [HttpDelete("notas/{id:int}")]
        public async Task<ActionResult> RemoverNota(int id)
        {
            var resultado = await _notaService.RemoverNotaAsync(id);
            if (!resultado) return NotFound();
            return NoContent();
        }
    }
}
