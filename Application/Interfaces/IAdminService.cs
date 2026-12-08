using Application.DTOs;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAdminService
    {
        Task<List<UsuarioDTO>> BuscarTodosUsuarios();
        Task<UsuarioDTO?> BuscarUsuarioPorId(int id);
        Task <bool> VincularUsuario(int id, CargoEnum cargo);
        Task <bool> RemoverUsuarioId(int id);
        Task<bool> CadastrarUsuario(LoginDTO login);
        Task<bool> AtualizarUsuario(int id, UsuarioDTO novoUsuario);

        Task AtualizarSenha(int id, AlterarSenhaDTO dto);

    }
}
