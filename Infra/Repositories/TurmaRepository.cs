using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class TurmaRepository : ITurmaRepository
    {
        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public TurmaRepository(EscolaDbContext context)
        {
            _context = context;
        }


        public async Task<TurmaEntity?> AtualizarTurmaAsync(TurmaEntity turma)
        {
            var existe = await _context.Turmas.AsNoTracking().AnyAsync(t => t.Id == turma.Id);

            if (!existe)
            {
                return null;
            }

            _context.Turmas.Update(turma);
            await SalvarAsync();
            return turma;
        }

        public async Task<List<TurmaEntity>> BuscarTodasAsTurmasAsync()
        {
            return await _context.Turmas.AsNoTracking().ToListAsync();
        }

        public async Task<List<AlunoEntity>> BuscarTodosAlunoDaTurmaAsync(int idTurma)
        {
            return await _context.Alunos.AsNoTracking().Where(a => a.TurmaId == idTurma).ToListAsync();
        }

        public async Task<List<TurmaEntity>> BuscarTodasAsTurmasPorProfessorIdAsync(int professorId)
        {
            var result = await _context.Turmas.Where(t => t.ProfessorId == professorId).ToListAsync();
            return result;
        }

        public async Task<TurmaEntity?> BuscarTurmaPorIdAsync(int id)
        {

            var result = await _context.Turmas.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

            if (result is null) 
            {
                return null;
            }
            else
            {

                return result;
            }
        }

        public async Task<TurmaEntity?> BuscarTurmaPorNumeroDaSalaAsync(int numeroSala)
        {
            var result = await _context.Turmas.AsNoTracking().FirstOrDefaultAsync(t => t.NumeroSala == numeroSala);

            if (result is null)
            {
                return null;
            }

            return result;
        }

        public async Task<TurmaEntity?> CriarTurmaAsync(TurmaEntity turma)
        {

            var existe = await _context.Turmas.AsNoTracking().AnyAsync(t => t.Id == turma.Id);
            
            if (!existe)
            {

                await _context.AddAsync(turma);
                await SalvarAsync();

                return turma;
            }
            else
            {
                return null;    

            }

        }

        public async Task<bool> RemoverTurmaPorIdAsync(int id )
        {
            var result = await _context.Turmas.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
            
            if (result is null)
            {
                return false;
            }
            else
            {

                _context.Remove(result);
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
