using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface IEventoRepository
    {
        Task<EventoEntity?> AdicionarEventoAsync(EventoEntity eventoEntity);
        Task<bool> RemoverEventoPorIdAsync(int eventoId);


        Task<EventoEntity?> BuscarEventoPorIdAsync(int idEvento);
        Task<List<EventoEntity>> BuscarTodosOsEventosAsync();
        Task<List<EventoEntity>> BuscarTodosOsEventosPorTipoAsync(TipoEventoEnum tipo);

        Task<List<EventoEntity>> BuscarTodosOsEventosDaTurmaAsync(int turmaId);

        Task<List<EventoEntity>> BuscarTodosOsEventosDoProfessorPeloIdAsync(int professor);
        Task<List<EventoEntity>?> BuscarEventosDoAlunoPeloIdAsync(int idAluno);


        Task<EventoEntity?> AtualizarEventoAsync(EventoEntity novoEvento);



        Task SalvarAsync();
    }
}
