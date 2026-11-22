using api.DTOs;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        [Route("login")]
        public async Task<UsuarioDTO> EfetuarLogin(LoginDTO login)
        {

  
        }
    }


}
