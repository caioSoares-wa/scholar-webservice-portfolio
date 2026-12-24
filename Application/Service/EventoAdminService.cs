using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Service
{
    public class EventoAdminService : IEventoAdminService
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly ITurmaRepository _turmaRepository;
        private readonly IProfessorRepository _professorRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public EventoAdminService( IEventoRepository eventoRepository,ITurmaRepository turmaRepository,IProfessorRepository professorRepository,IUsuarioRepository usuarioRepository)
        {
            _eventoRepository = eventoRepository;
            _turmaRepository = turmaRepository;
            _professorRepository = professorRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<EventoAdminDTO>> BuscarTodosEventosAsync(DateTime? inicio = null, DateTime? fim = null)
        {
            var eventos = await _eventoRepository.BuscarTodosOsEventosAsync();

            if (inicio.HasValue)
            {
                eventos = eventos.Where(e => e.Fim >= inicio.Value).ToList();
            }

            if (fim.HasValue)
            {
                eventos = eventos.Where(e => e.Inicio <= fim.Value).ToList();
            }

            return await MapearParaDTO(eventos);
        }

        public async Task<EventoAdminDTO?> BuscarEventoPorIdAsync(int id)
        {
            var evento = await _eventoRepository.BuscarEventoPorIdAsync(id);
            if (evento == null) return null;

            var lista = await MapearParaDTO(new List<EventoEntity> { evento });
            return lista.FirstOrDefault();
        }

        public async Task<EventoAdminDTO> CriarEventoAsync(EventoAdminDTO evento)
        {
            var novoEvento = EventoEntity.CriarEvento(
                evento.TurmaId,
                evento.ProfessorId,
                evento.TipoEvento,
                evento.Materia,
                evento.Descricao,
                evento.Inicio,
                evento.Fim);

            await _eventoRepository.AdicionarEventoAsync(novoEvento);
            await _eventoRepository.SalvarAsync();

            return await BuscarEventoPorIdAsync(novoEvento.Id) ?? throw new Exception("Erro ao criar evento");
        }

        public async Task<EventoAdminDTO> AtualizarEventoAsync(int id, EventoAdminDTO eventoDto)
        {
            if (eventoDto.Fim < eventoDto.Inicio)
                throw new Exception("A data de fim não pode ser anterior à de início.");

            var evento = await _eventoRepository.BuscarEventoPorIdAsync(id);
            if (evento == null) throw new KeyNotFoundException("Evento não encontrado");

            evento.MudarTurmaId(eventoDto.TurmaId);
            evento.MudarProfessorId(eventoDto.ProfessorId);
            if (eventoDto.Materia.HasValue && eventoDto.Materia != evento.Materia)
                evento.MudarMateria(eventoDto.Materia.Value);
            if (eventoDto.TipoEvento != evento.TipoEvento)
                evento.MudarTipoEvento(eventoDto.TipoEvento);
            evento.MudarDescricao(eventoDto.Descricao);
            if (eventoDto.Inicio != evento.Inicio)
                evento.MudarDataDeInicio(eventoDto.Inicio);
            if (eventoDto.Fim != evento.Fim)
                evento.MudarDataFinal(eventoDto.Fim);

            await _eventoRepository.AtualizarEventoAsync(evento);
            await _eventoRepository.SalvarAsync();

            return await BuscarEventoPorIdAsync(id) ?? throw new Exception("Erro ao atualizar evento");
        }

        public async Task<bool> RemoverEventoAsync(int id)
        {
            var resultado = await _eventoRepository.RemoverEventoPorIdAsync(id);
            if (resultado) await _eventoRepository.SalvarAsync();
            return resultado;
        }

        private async Task<List<EventoAdminDTO>> MapearParaDTO(List<EventoEntity> eventos)
        {
            var dtos = new List<EventoAdminDTO>();

            foreach (var e in eventos)
            {
                
                var turma = await _turmaRepository.BuscarTurmaPorIdAsync(e.TurmaId);
                
                // e.ProfessorId é a FK para ProfessorEntity.Id (tabela Professores).
                // Por isso buscamos por Id, e não por UsuarioId.
                var professor = await _professorRepository.BuscarProfessorPorIdAsync(e.ProfessorId);
                string professorNome = "N/A";
                if (professor != null)
                {
                    var usuario = await _usuarioRepository.BuscarUsuarioByIdAsync(professor.UsuarioId);

                    professorNome = usuario?.Nome ?? "N/A";
                }

                dtos.Add(new EventoAdminDTO
                {
                    Id = e.Id,
                    TurmaId = e.TurmaId,
                    TurmaNome = turma != null ? $"Sala {turma.NumeroSala}" : "N/A",
                    ProfessorId = e.ProfessorId,
                    ProfessorNome = professorNome,
                    Materia = e.Materia,
                    TipoEvento = e.TipoEvento,
                    Descricao = e.Descricao,
                    Inicio = e.Inicio,
                    Fim = e.Fim
                });
            }
            return dtos;
        }
    }
}
