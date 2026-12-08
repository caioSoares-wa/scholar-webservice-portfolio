using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class NotaRepository : INotaRepository
    {
        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public NotaRepository(EscolaDbContext context)
        {


            _context = context;
        }

        public async Task<NotaEntity?> AdicionarNotaAsync(NotaEntity nota)
        {
            //o Id de uma nota nova ainda é 0, então a duplicidade é checada pelo par aluno + evento (mesmo índice único do DbContext)
            var existe = await _context.Notas.AsNoTracking().AnyAsync(n => n.AlunoId == nota.AlunoId && n.EventoId == nota.EventoId);

            if (!existe)
            {

                await _context.AddAsync(nota);
                await SalvarAsync();
                return nota;
            }
            else
            {
                return null;
            }


        }

        public async Task<NotaEntity?> AtualizarNotaAsync(NotaEntity nota)
        {

            var existe = await _context.Notas.AsNoTracking().AnyAsync(n => n.Id == nota.Id);

            if (!existe)
            {
                return null;
            }

            _context.Notas.Update(nota);
            await SalvarAsync();

            return nota;
        }

        public async Task<NotaEntity?> BuscarNotaPorIdAsync(int id)
        {
            var result = await _context.Notas.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);

            if (result is null)
            {
                return null;
            }
            else
            {
                return result;
            }
        }

        public async Task<List<NotaEntity>> BuscarTodasNotasAlunoAsync(int alunoId)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Notas.AsNoTracking().Where(n => n.AlunoId == alunoId).ToListAsync();
        }

        public async Task<bool> RemoverNotaPorIdAsync(int id)
        {

            var result = await _context.Notas.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);

            if (result is null)
            {
                return false;
            }
            else
            {

                _context.Notas.Remove(result);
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