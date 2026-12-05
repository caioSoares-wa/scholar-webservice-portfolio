using Application.DTOs;
using Application.Interfaces;
using Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api")]
    
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;


        public AdminController(IAdminService admin)
        {
            _adminService = admin;
        }

        [HttpGet("admin/pegar-usuarios")]
        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {
            var usuarios = await _adminService.BuscarTodosUsuarios();

            return usuarios;
        }

        [HttpPost("admin/cadastrar-usuario")]
        public async Task<ActionResult> EfetuarCadastro([FromBody] LoginDTO login)
        {
            try
            {
                await _adminService.CadastrarUsuario(login);


                return Created();
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        
    } 
}
