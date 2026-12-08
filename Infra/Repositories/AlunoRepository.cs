using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace Infra.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public AlunoRepository (EscolaDbContext context)
        {
            _context = context;
        }


        public async Task<AlunoEntity?> AdicionarAlunoAsync(AlunoEntity aluno)
        {
            var existe = await _context.Alunos.AsNoTracking().AnyAsync(a => a.Id == aluno.Id);

            if (!existe)
            {
                await _context.Alunos.AddAsync(aluno);
                await SalvarAsync();
                return aluno;

            }
            else
            {
                return null;
            }

        }

        public async Task<AlunoEntity?> AtualizarAlunoAsync(AlunoEntity aluno)
        {
            var existe = await _context.Alunos.AsNoTracking().AnyAsync(a => a.Id == aluno.Id);

            if (!existe)
            {
                return null;
            }
            else
            {
                _context.Alunos.Update(aluno);
                await SalvarAsync();
                return aluno;
            }
        }

        public async Task<AlunoEntity?> BuscarAlunoByIdAsync(int id)
        {
            var result = await _context.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

            if (result is null)
            {
                return null;
            }

            return result;
        }

        public async Task<AlunoEntity?> BuscarAlunoByUsuarioIdAsync(int id)
        {
            var result = await _context.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.UsuarioId == id);

            if (result is null)
            {
                return null;
            }

            return result;
        }

        public async Task<List<AlunoEntity>> BuscarTodosOsAlunosAsync()
        {

            var result = await _context.Alunos.AsNoTracking().ToListAsync();
            return result;
        }

        public async Task<bool> RemoverAlunoByIdAsync(int id)
        {
            var result = await _context.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);

            if ( result is null)
            {
                return false;
            }
            else
            {

            _context.Alunos.Remove(result);

            await SalvarAsync();

            return true;

            }

        }

        public async Task SalvarAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
