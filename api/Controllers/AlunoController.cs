using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace api.Controllers
{
    [ApiController]
    [Route("api/aluno")]
    [Authorize(Roles = "ALUNO")]
    public class AlunoController : ControllerBase
    {

        private readonly IAlunoService _alunoService;


        public AlunoController (IAlunoService alunoservice)
        {
            _alunoService = alunoservice;
        }

        [HttpGet("/info/eu")]
        public async Task<ActionResult> PegarMinhasInformacoes()
        {

            

            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(idClaim))
            {
                return Unauthorized();
            }


            if (!int.TryParse(idClaim, out var idUsuario))
            {
                return BadRequest();
            }

            var result = await _alunoService.BuscarAlunoAsync(idUsuario);



            return Ok(result);
        } 

    }
}
