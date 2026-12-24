using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;

namespace Application.Service
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _professor;
        private readonly IUsuarioRepository _usuario;
        private readonly ITurmaRepository _turmas;
        private readonly IEventoRepository _evento;

        public ProfessorService(IProfessorRepository repository, IUsuarioRepository usuario, ITurmaRepository turma, IEventoRepository evento)
        {
            _evento = evento;
            _professor = repository;
            _usuario = usuario;
            _turmas = turma;
        }

     
        public async Task<ProfessorDTO?> PegarInfoProfessor(int usuarioId)
        {
            ProfessorDTO novoProfessor = new();



            var usuario = await _usuario.BuscarUsuarioByIdAsync(usuarioId);

            if (usuario is null)
            {
                return null;
            }

            var professor = await _professor.BuscarProfessorPorIdUsuarioAsync(usuario.Id);

            if (professor is null)
            {
                return null;
            }


            var turmas = await _turmas.BuscarTodasAsTurmasPorProfessorIdAsync(professor.Id);

            
            foreach (var turma in turmas)
            {
                var nT = new TurmaDTO()
                {
                    Id = turma.Id,
                    NumeroSala = turma.NumeroSala
                };

                novoProfessor.TurmasResponsaveis.Add(nT);
            }



            var eventos = await _evento.BuscarTodosOsEventosDoProfessorPeloIdAsync(professor.Id);

            foreach (var evento in eventos)
            {
                var nP = new EventoDTO()
                {
                    Id = evento.Id,
                    TurmaId = evento.TurmaId,
                    ProfessorId = evento.ProfessorId,
                    Descricao = evento.Descricao,
                    Materia = evento.Materia,
                    TipoEvento = evento.TipoEvento,
                    Inicio = evento.Inicio,
                    Fim = evento.Fim
                };
                novoProfessor.EventosProfessor.Add(nP);
            }


            novoProfessor.Email = usuario.Email;
            novoProfessor.Nome = usuario.Nome;


            int diasProxEvento = 0;
            foreach (var evento in eventos) {
                
                if (evento.Inicio.Day  < diasProxEvento)
                {

                }
                
            }

           

            return novoProfessor;

        }
    
    
    
    
    }




}
