using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface INotaRepository
    {
        Task<NotaEntity?> AdicionarNotaAsync(NotaEntity nota);
        Task<bool> RemoverNotaPorIdAsync(int notaId);

        Task<NotaEntity?> AtualizarNotaAsync(NotaEntity nota);
        Task<NotaEntity?> BuscarNotaPorIdAsync(int id);

        Task<List<NotaEntity>> BuscarTodasNotasAlunoAsync(int alunoId);

        

        Task SalvarAsync();
    }
}
