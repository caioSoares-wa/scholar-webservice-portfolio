using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Repositories
{
    public interface IAlunoRepository
    {
        Task<AlunoEntity?> BuscarAlunoByIdAsync(int id);
        Task<AlunoEntity?> BuscarAlunoByUsuarioIdAsync(int id);

        Task<List<AlunoEntity>> BuscarTodosOsAlunosAsync();

        Task<AlunoEntity?> AdicionarAlunoAsync(AlunoEntity aluno);
        Task<AlunoEntity?> AtualizarAlunoAsync(AlunoEntity aluno);
        Task<bool> RemoverAlunoByIdAsync(int id);
        

        Task SalvarAsync();
    }
}
