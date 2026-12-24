using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly EscolaDbContext _context;

        //injeção de dependencia do "banco"
        public ProfessorRepository (EscolaDbContext context)
        {
            _context = context;
        }

        public async Task<ProfessorEntity?> AdicionarProfessorAsync(ProfessorEntity professor)
        {

            var existe = await _context.Professores.AsNoTracking().AnyAsync(p => p.Id == professor.Id);

            if (!existe)
            {

                await _context.AddAsync(professor);
                await SalvarAsync();

                return professor;
            }

            return null;
        }

        public async Task<ProfessorEntity?> AtualizarProfessorAsync(ProfessorEntity professor)
        {
            var existe = await _context.Professores.AsNoTracking().AnyAsync(p => p.Id == professor.Id);

            if (!existe)
            {
                return null;
            }

            _context.Professores.Update(professor);
            await SalvarAsync();
            return professor;
        }

        public async Task<ProfessorEntity?> BuscarProfessorPorIdAsync(int id)
        {
            return await _context.Professores.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ProfessorEntity?> BuscarProfessorPorIdUsuarioAsync(int idUsuario)
        {
            var result = await _context.Professores.AsNoTracking().FirstOrDefaultAsync(p => p.UsuarioId == idUsuario);

            if (result is null)
            {
                return null;
            }

            return result;
        }

        public async Task<List<ProfessorEntity>> BuscarTodosOsProfessoresAsync()
        {
            return await _context.Professores.AsNoTracking().ToListAsync();
        }

        public async Task<bool> RemoverProfessorAsync(ProfessorEntity professor)
        {
            var existe = await _context.Professores.AsNoTracking().AnyAsync(p => p.Id == professor.Id);

            if (!existe)
            {
                return false;
            }
            else
            {

                _context.Professores.Remove(professor);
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
