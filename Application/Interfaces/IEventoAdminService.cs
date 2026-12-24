using Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEventoAdminService
    {
        Task<List<EventoAdminDTO>> BuscarTodosEventosAsync(DateTime? inicio = null, DateTime? fim = null);
        Task<EventoAdminDTO?> BuscarEventoPorIdAsync(int id);
        Task<EventoAdminDTO> CriarEventoAsync(EventoAdminDTO evento);
        Task<EventoAdminDTO> AtualizarEventoAsync(int id, EventoAdminDTO evento);
        Task<bool> RemoverEventoAsync(int id);
    }
}
