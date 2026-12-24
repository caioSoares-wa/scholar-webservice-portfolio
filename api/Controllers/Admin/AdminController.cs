using Application.DTOs;
using Application.Interfaces;
using Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace api.Controllers.Admin
{
    [ApiController]
    [Route("api")]
    [Authorize(Roles = "ADMIN")]
   
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;


        public AdminController(IAdminService admin)
        {
            _adminService = admin;
        }

        [HttpGet("admin/usuarios")]
        public async Task<ActionResult<List<UsuarioDTO>>> BuscarTodosUsuarios()
        {
            var usuarios = await _adminService.BuscarTodosUsuarios();

            return Ok(usuarios);
        }

        [HttpGet("admin/usuario/{id:int}")]
        public async Task<ActionResult<UsuarioDTO>> BuscarUsuarioPorId([FromRoute] int id)
        {
            var result = await _adminService.BuscarUsuarioPorId(id);

            if (result is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }

        }

        [HttpPost("admin/usuario")]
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

        [HttpDelete("admin/usuario/{id:int}")]
        public async Task<ActionResult> RemoverUsuarioPorId([FromRoute] int id)
        {
            var result =  await _adminService.RemoverUsuarioId(id);

            if (result)
            {
                return NoContent();
            }
            else
            {
                return BadRequest();
            }

        }

        [HttpPut("admin/usuario/{id:int}")]
        public async Task<ActionResult<UsuarioDTO>> AtualizarUsuarioPorId([FromBody]UsuarioDTO usuario, [FromRoute] int id)
        {
            var result = await _adminService.AtualizarUsuario(id,usuario);

            if (result)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPut("admin/usuario/senha/{id:int}")]
        public async Task<ActionResult<UsuarioDTO>> AlteraSenhaPorId([FromBody] AlterarSenhaDTO alterarSenha , [FromRoute] int id)
        {
            try
            {
                await _adminService.AtualizarSenha(id, alterarSenha);

                return Ok();
            }
            catch (KeyNotFoundException ex)
            {

                return NotFound(new { Mensagem = ex.Message });
            }
            catch (Exception ex) 
            {

                return BadRequest(new { Mensagem = ex.Message});
            }

        }
    } 
}
