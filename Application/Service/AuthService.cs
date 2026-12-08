using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;
using Domain.Enums;
using System.Net;
using Domain.Entities;


namespace Application.Service
{
    public class AuthService : IAuthService
    {
        //injeção de dependencia do usuario e do senha hasher
        public readonly IUsuarioRepository _usuarioRepository;
        public readonly ISenhaHasher _senhaHasher;

        public readonly ITokenService _tokenService;



        public AuthService(IUsuarioRepository usuario, ISenhaHasher senha, ITokenService token)
        {
            _usuarioRepository = usuario;
            _senhaHasher = senha;
            _tokenService = token;
        }


     

        public async Task<LoginResponseDTO> FazerLoginAsync(string email, string senha)
        {




            return new LoginResponseDTO();

        }



    }

}

