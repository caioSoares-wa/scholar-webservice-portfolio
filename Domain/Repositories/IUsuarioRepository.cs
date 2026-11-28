using Domain.Entities;
using Domain.Enums;

namespace Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<UsuarioEntity?> BuscarUsuarioAsync(string email);
        Task<UsuarioEntity?> BuscarUsuarioByIdAsync(int id);
        Task<List<UsuarioEntity>> BuscarTodosUsuariosAsync();
        Task <bool> FazerCadastroAsync(string email, string senha , string? nome);
        Task<bool> VincularUsuarioAsync(int id, CargoEnum cargo);
        Task<bool> RemoverUsuarioIdAsync(int id);
        Task<UsuarioEntity?> AtualizarUsuarioAsync(int id, UsuarioEntity novoUsuario);

        Task SalvarAsync();

    }
}
