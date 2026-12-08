using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface IPresencaRepository
    {
        Task<PresencaEntity?> BuscarPresencaPorIdAsync(int id);
        Task<List<PresencaEntity>> BuscarPresencaPorEventoAsync(int eventoId);

        Task<List<PresencaEntity>> BuscarPresencaPorAlunoAsync(int alunoId);

        Task<bool> RemoverPresencaPorIdAsync(int presencaId);

        Task<PresencaEntity?> AdicionarPresencaAsync(PresencaEntity presenca);

        Task<PresencaEntity?> AtualizarPresencaAsync(PresencaEntity presenca);



        Task SalvarAsync();
    }
}
