using Domain.Entities;
using Domain.Enums;

namespace Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<UsuarioEntity?> BuscarUsuarioPorEmailAsync(string email);
        Task<UsuarioEntity?> BuscarUsuarioByIdAsync(int id);
        Task<List<UsuarioEntity>> BuscarTodosUsuariosAsync();
        Task<bool> FazerCadastroAsync(UsuarioEntity usuario);
        Task<bool> RemoverUsuarioIdAsync(int usuarioId);
        Task<UsuarioEntity?> AtualizarUsuarioAsync(UsuarioEntity usuario);

        Task SalvarAsync();

    }
}
