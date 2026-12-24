using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IPresencaAdminService
    {
        Task<List<PresencaAlunoDTO>> BuscarPresencaTodosAsync(DateTime? data = null);
        Task<PresencaAlunoDTO> MarcarPresencaAsync(PresencaAlunoDTO presenca);
        Task<PresencaAlunoDTO> AtualizarPresencaAsync(int id, bool presente);
    }
}
