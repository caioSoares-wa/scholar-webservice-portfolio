using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public  interface ITurmaRepository
    {

        Task<TurmaEntity?> BuscarTurmaPorIdAsync(int id);
        Task<List<TurmaEntity>> BuscarTodasAsTurmasAsync();
        Task<TurmaEntity?> BuscarTurmaPorNumeroDaSalaAsync(int numeroSala);

        Task<bool> RemoverTurmaPorIdAsync(int turmaId);

        Task<TurmaEntity?> CriarTurmaAsync(TurmaEntity turma);

        Task<TurmaEntity?> AtualizarTurmaAsync(TurmaEntity turma);


        Task SalvarAsync();
    }
}
