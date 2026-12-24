using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Service
{
    public class NotaAdminService : INotaAdminService
    {
        private readonly INotaRepository _notaRepository;
        private readonly IEventoRepository _eventoRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IProfessorRepository _professorRepository;

        public NotaAdminService(
            INotaRepository notaRepository,
            IEventoRepository eventoRepository,
            IAlunoRepository alunoRepository,
            IUsuarioRepository usuarioRepository,
            IProfessorRepository professorRepository)
        {
            _notaRepository = notaRepository;
            _eventoRepository = eventoRepository;
            _alunoRepository = alunoRepository;
            _usuarioRepository = usuarioRepository;
            _professorRepository = professorRepository;
        }

        public async Task<List<AlunoComNotasDTO>> BuscarNotasTodosAlunosAsync()
        {
            var alunos = await _alunoRepository.BuscarTodosOsAlunosAsync();
            var resultado = new List<AlunoComNotasDTO>();

            foreach (var aluno in alunos)
            {
                var usuario = await _usuarioRepository.BuscarUsuarioByIdAsync(aluno.UsuarioId);
                var notas = await _notaRepository.BuscarTodasNotasAlunoAsync(aluno.Id);

                var notasPorMateria = notas
                    .GroupBy(n => n.Materia)
                    .Select(g => new NotaResumoDTO
                    {
                        Materia = g.Key.ToString(),
                        Media = g.Average(n => (double)n.Valor / n.ValorMaximo * 10),
                        QtdAvaliacoes = g.Count()
                    })
                    .ToList();

                resultado.Add(new AlunoComNotasDTO
                {
                    Id = aluno.Id,
                    Nome = usuario?.Nome ?? "N/A",
                    Matricula = aluno.Matricula,
                    Notas = notasPorMateria
                });
            }

            return resultado;
        }

        public async Task<List<NotaAdminDTO>> BuscarNotasAlunoAsync(int alunoId)
        {
            var notas = await _notaRepository.BuscarTodasNotasAlunoAsync(alunoId);
            var resultado = new List<NotaAdminDTO>();

            foreach (var nota in notas)
            {
                resultado.Add(await MapearParaDTO(nota));
            }

            return resultado.OrderByDescending(n => n.DataLancamento).ToList();
        }

        public async Task<NotaAdminDTO> CriarNotaAsync(NotaAdminDTO notaDto)
        {
            var nota = NotaEntity.CriarNota(
                notaDto.AlunoId,
                notaDto.EventoId,
                notaDto.Materia,
                notaDto.TipoNota,
                notaDto.Nota,
                notaDto.NotaMaxima,
                notaDto.Descricao);

            await _notaRepository.AdicionarNotaAsync(nota);
            await _notaRepository.SalvarAsync();

            return await BuscarNotaPorIdAsync(nota.Id) ?? throw new Exception("Erro ao criar nota");
        }

        public async Task<NotaAdminDTO> AtualizarNotaAsync(int id, NotaAdminDTO notaDto)
        {
            var nota = await _notaRepository.BuscarNotaPorIdAsync(id);
            if (nota == null) throw new KeyNotFoundException("Nota não encontrada");

            nota.MudarValorDaNota(notaDto.Nota);
            nota.MudarValorMaximoDaNota(notaDto.NotaMaxima);
            nota.MudarDescricao(notaDto.Descricao);
            if (notaDto.TipoNota != nota.TipoNota)
                nota.MudarTipoDeNota(notaDto.TipoNota);

            await _notaRepository.AtualizarNotaAsync(nota);
            await _notaRepository.SalvarAsync();

            return await BuscarNotaPorIdAsync(id) ?? throw new Exception("Erro ao atualizar nota");
        }

        public async Task<bool> RemoverNotaAsync(int id)
        {
            var resultado = await _notaRepository.RemoverNotaPorIdAsync(id);
            if (resultado) await _notaRepository.SalvarAsync();
            return resultado;
        }

        private async Task<NotaAdminDTO?> BuscarNotaPorIdAsync(int id)
        {
            var nota = await _notaRepository.BuscarNotaPorIdAsync(id);
            if (nota == null) return null;

            return await MapearParaDTO(nota);
        }

        private async Task<NotaAdminDTO> MapearParaDTO(NotaEntity nota)
        {
            var evento = await _eventoRepository.BuscarEventoPorIdAsync(nota.EventoId);
            string professorNome = "N/A";
            if (evento != null)
            {
                var professor = await _professorRepository.BuscarProfessorPorIdUsuarioAsync(evento.ProfessorId);
                if (professor != null)
                {
                    var usuario = await _usuarioRepository.BuscarUsuarioByIdAsync(professor.UsuarioId);
                    professorNome = usuario?.Nome ?? "N/A";
                }
            }

            return new NotaAdminDTO
            {
                Id = nota.Id,
                AlunoId = nota.AlunoId,
                EventoId = nota.EventoId,
                Materia = nota.Materia,
                TipoNota = nota.TipoNota,
                Nota = nota.Valor,
                NotaMaxima = nota.ValorMaximo,
                Descricao = nota.Descricao,
                ProfessorNome = professorNome,
                DataLancamento = nota.Data
            };
        }
    }
}
