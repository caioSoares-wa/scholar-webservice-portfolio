
using Application.Interfaces;
using front.DTOs;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class LoginController : ControllerBase
    {

        public readonly IAuthService _authService;

        public LoginController(IAuthService auth)
        {
            _authService = auth;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<UsuarioDTO>> EfetuarLogin([FromBody] LoginDTO login)
        {
           var usuarioInfo = await _authService.FazerLogin(login.Email, login.Senha);

            return Ok(usuarioInfo);
        }


        [HttpPost("cadastro")]
        public async Task<ActionResult> EfetuarCadastro([FromBody] LoginDTO login)
        {
            try
            {
                await _authService.FazerCadastro(login.Email, login.Senha);


                return Created();
            } catch (Exception ex) {
                
                return BadRequest(ex.Message);
            }


        }
        
    }


}
