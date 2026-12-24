using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class EventoRepository : IEventoRepository
    {
        private readonly EscolaDbContext _context;
        //injeção de dependencia do "banco"
        public EventoRepository(EscolaDbContext context)
        {


            _context = context;
        }

        public async Task<EventoEntity?> AdicionarEventoAsync(EventoEntity evento)
        {

            var existe = await _context.Eventos.AsNoTracking().AnyAsync(p => p.Id == evento.Id);

            if (!existe)
            {

                await _context.AddAsync(evento);
                await SalvarAsync();
                return evento;
            }
            else
            {
                return null;
            }

            
        }

        public async Task<List<EventoEntity>> BuscarTodosOsEventosDoProfessorPeloIdAsync(int idProfessor)
        {
            return await _context.Eventos.AsNoTracking().Where(e => e.ProfessorId == idProfessor).ToListAsync();
        }

        public async Task<List<EventoEntity>?> BuscarEventosDoAlunoPeloIdAsync(int idAluno)
        {
            var aluno = await _context.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == idAluno);
            if (aluno is null)
            {
                return null;
            }


            return await _context.Eventos.AsNoTracking().Where(e => e.TurmaId == aluno.TurmaId).ToListAsync();
        }


        public async Task<EventoEntity?> AtualizarEventoAsync(EventoEntity evento)
        {
      
            var existe = await _context.Eventos.AsNoTracking().AnyAsync(e => e.Id == evento.Id);

            if (!existe)
            {
                return null;
            }

            _context.Eventos.Update(evento);
            await SalvarAsync();

            return evento;
        }

        public async Task<EventoEntity?> BuscarEventoPorIdAsync(int idEvento)
        {
            var result = await _context.Eventos.AsNoTracking().FirstOrDefaultAsync(e => e.Id == idEvento);

            if (result is null)
            {
                return null;
            }
            else
            {
                return result;
            }  
        }

        public async Task<List<EventoEntity>> BuscarTodosOsEventosAsync()
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Eventos.AsNoTracking().ToListAsync();
        }

        public async Task<List<EventoEntity>> BuscarTodosOsEventosDaTurmaAsync(int turmaId)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Eventos.AsNoTracking().Where(e => e.TurmaId == turmaId).ToListAsync();
        }

        public async Task<List<EventoEntity>> BuscarTodosOsEventosDoProfessorAsync(int professorId)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Eventos.AsNoTracking().Where(e => e.ProfessorId == professorId).ToListAsync();
        }

        public async Task<List<EventoEntity>> BuscarTodosOsEventosPorTipoAsync(TipoEventoEnum tipo)
        {
            //se não achar de qualquer forma volta uma lista vazia, então n precisa tratar
            return await _context.Eventos.AsNoTracking().Where(e => e.TipoEvento == tipo).ToListAsync();
        }

        public async Task<bool> RemoverEventoPorIdAsync(int id )
        {
            
            var result = await _context.Eventos.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);

            if (result is null)
            {
                return false;
            }
            else
            {

                _context.Eventos.Remove(result);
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