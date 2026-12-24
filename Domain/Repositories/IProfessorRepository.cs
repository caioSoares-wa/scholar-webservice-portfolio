using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface IProfessorRepository
    {
        Task<ProfessorEntity?> AdicionarProfessorAsync(ProfessorEntity professor);
        Task<ProfessorEntity?> BuscarProfessorPorIdAsync(int id);
        Task<ProfessorEntity?> BuscarProfessorPorIdUsuarioAsync(int idUsuario);
        Task<List<ProfessorEntity>> BuscarTodosOsProfessoresAsync();

        Task<bool> RemoverProfessorAsync(ProfessorEntity professor);

        Task<ProfessorEntity?> AtualizarProfessorAsync(ProfessorEntity professor);

        Task SalvarAsync();
    }
}
