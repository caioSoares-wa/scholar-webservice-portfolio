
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
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDTO>> EfetuarLogin([FromBody] LoginDTO login)
        {

            if (login == null)
            {
                return BadRequest();
            }


            try
            {
                var usuarioInfo = await _authService.FazerLoginAsync(login.Email, login.Senha);
                return Ok(usuarioInfo);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }

        }


        

        [Authorize]
        [HttpPost("alterar-senha")]
        public async Task<ActionResult> AlterarSenha()
        {
            return Ok();
        }
    }


}
