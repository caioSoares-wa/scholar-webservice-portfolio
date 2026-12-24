using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface INotaAdminService
    {
        Task<List<AlunoComNotasDTO>> BuscarNotasTodosAlunosAsync();
        Task<List<NotaAdminDTO>> BuscarNotasAlunoAsync(int alunoId);
        Task<NotaAdminDTO> CriarNotaAsync(NotaAdminDTO nota);
        Task<NotaAdminDTO> AtualizarNotaAsync(int id, NotaAdminDTO nota);
        Task<bool> RemoverNotaAsync(int id);
    }
}
