using Domain.Entities;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class PresencaRepository : IPresencaRepository
    {
        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public PresencaRepository(EscolaDbContext context)
        {


            _context = context;
        }

        public async Task<PresencaEntity?> AdicionarPresencaAsync(PresencaEntity presenca)
        {
            //o Id de uma presença nova ainda é 0, então a duplicidade é checada pelo par aluno + evento (mesmo índice único do DbContext)
            var existe = await _context.Presencas.AsNoTracking().AnyAsync(p => p.AlunoId == presenca.AlunoId && p.EventoId == presenca.EventoId);

            if (!existe)
            {

                await _context.AddAsync(presenca);
                await SalvarAsync();
                return presenca;
            }
            else
            {
                return null;
            }


        }

        public async Task<PresencaEntity?> AtualizarPresencaAsync(PresencaEntity presenca)
        {

            var existe = await _context.Presencas.AsNoTracking().AnyAsync(p => p.Id == presenca.Id);

            if (!existe)
            {
                return null;
            }

            _context.Presencas.Update(presenca);
            await SalvarAsync();

            return presenca;
        }

        public async Task<List<PresencaEntity>> BuscarPresencaPorAlunoAsync(int alunoId)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Presencas.AsNoTracking().Where(p => p.AlunoId == alunoId).ToListAsync();
        }

        public async Task<List<PresencaEntity>> BuscarPresencaPorEventoAsync(int eventoId)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Presencas.AsNoTracking().Where(p => p.EventoId == eventoId).ToListAsync();
        }

        public async Task<PresencaEntity?> BuscarPresencaPorIdAsync(int id)
        {
            var result = await _context.Presencas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (result is null)
            {
                return null;
            }
            else
            {
                return result;
            }
        }

        public async Task<bool> RemoverPresencaPorIdAsync(int id)
        {

            var result = await _context.Presencas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (result is null)
            {
                return false;
            }
            else
            {

                _context.Presencas.Remove(result);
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