using Application.DTOs;
using Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAdminService
    {
        Task<List<UsuarioDTO>> BuscarTodosUsuarios();
        Task <bool> VincularUsuario(int id, CargoEnum cargo);
        Task <bool> RemoverUsuarioId(int id);
        Task<bool> AtualizarUsuario(int id, UsuarioDTO novoUsuario);

        Task AtualizarSenha(int id, AlterarSenhaDTO dto);

    }
}
