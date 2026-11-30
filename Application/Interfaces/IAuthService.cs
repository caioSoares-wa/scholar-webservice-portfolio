using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;


namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> FazerLoginAsync(string email, string senha );
        Task  FazerCadastroAsync(string email,string senha,string? nome);

    }
}
