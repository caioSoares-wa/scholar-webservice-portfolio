using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.Controllers
{
    [ApiController]
    [Route("api/professor")]
    [Authorize(Roles = "PROFESSOR")]
    public class ProfessorController : ControllerBase
    {
        private readonly IProfessorService _professorService;

        public ProfessorController(IProfessorService prof)
        {
            _professorService = prof;
        }

        [HttpGet("info/eu")]
        public async Task<ActionResult<ProfessorDTO>> PegarInfo()
        {
            var claimId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(claimId,out var usuarioId))
            {
                return Unauthorized("Token Inválido para o tipo de requisição.");
            }

            var result = await _professorService.PegarInfoProfessor(usuarioId);

            if (result is null)
            {
                return NotFound();
            }

            return result;
        }


    }
}
