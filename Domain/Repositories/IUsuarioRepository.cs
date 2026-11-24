using Domain.Entities;

namespace Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<UsuarioEntity?> BuscarUsuarioAsync(string email);
        Task FazerCadastroAsync(string email, string senha );
    }
}
