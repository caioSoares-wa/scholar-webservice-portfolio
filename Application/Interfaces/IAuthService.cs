using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;


namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<UsuarioDTO> FazerLogin(string email, string senha );
        Task FazerCadastro(string email,string senha);

    }
}
