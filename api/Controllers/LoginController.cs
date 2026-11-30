
using Application.Interfaces;
using front.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class LoginController : ControllerBase
    {

        private readonly IAuthService _authService;

        public LoginController(IAuthService auth)
        {
            _authService = auth;
            
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<LoginResponseDTO>> EfetuarLogin([FromBody] LoginDTO login)
        {

            if (login == null)
            {
                return BadRequest();
            }



            var usuarioInfo = await _authService.FazerLoginAsync(login.Email, login.Senha);




            return Ok(usuarioInfo);
        }


        [HttpPost("cadastro")]
        public async Task<ActionResult> EfetuarCadastro([FromBody] LoginDTO login)
        {
            try
            {
                await _authService.FazerCadastroAsync(login.Email, login.Senha, login?.Nome);


                return Created();
            } catch (Exception ex) {
                
                return BadRequest(ex.Message);
            }


        }

        [HttpPost("alterar-senha")]
        [Authorize]
        public async Task<ActionResult> AlterarSenha()
        {
            return Ok();
        }
    }


}
