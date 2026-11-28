using Application.DTOs;
using Application.Interfaces;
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

        [HttpPost("api/admin/pegar-usuarios")]
        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {
            var usuarios = await _adminService.BuscarTodosUsuarios();

            return usuarios;
        }
    }
}
