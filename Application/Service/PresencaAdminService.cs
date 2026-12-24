using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;

namespace Application.Service
{
    public class PresencaAdminService : IPresencaAdminService
    {
        private readonly IPresencaRepository _presencaRepository;
        private readonly IEventoRepository _eventoRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public PresencaAdminService(
            IPresencaRepository presencaRepository,
            IEventoRepository eventoRepository,
            IAlunoRepository alunoRepository,
            IUsuarioRepository usuarioRepository)
        {
            _presencaRepository = presencaRepository;
            _eventoRepository = eventoRepository;
            _alunoRepository = alunoRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<PresencaAlunoDTO>> BuscarPresencaTodosAsync(DateTime? data = null)
        {
            var eventos = await _eventoRepository.BuscarTodosOsEventosAsync();

            if (data.HasValue)
            {
                var dataOnly = DateOnly.FromDateTime(data.Value);
                eventos = eventos.Where(e => DateOnly.FromDateTime(e.Inicio) == dataOnly ||
                                              DateOnly.FromDateTime(e.Fim) == dataOnly).ToList();
            }

            var resultado = new List<PresencaAlunoDTO>();

            foreach (var evento in eventos)
            {
                var presencas = await _presencaRepository.BuscarPresencaPorEventoAsync(evento.Id);

                foreach (var p in presencas)
                {
                    resultado.Add(await MapearParaDTO(p, evento));
                }
            }

            return resultado.OrderByDescending(r => r.Data).ToList();
        }

        public async Task<PresencaAlunoDTO> MarcarPresencaAsync(PresencaAlunoDTO presencaDto)
        {
            var presencas = await _presencaRepository.BuscarPresencaPorEventoAsync(presencaDto.EventoId);
            var existente = presencas.FirstOrDefault(p => p.AlunoId == presencaDto.AlunoId);

            if (existente != null)
            {
                existente.MudarPresenca(presencaDto.Presente);
                await _presencaRepository.AtualizarPresencaAsync(existente);
            }
            else
            {
                var nova = PresencaEntity.CriarPresenca(presencaDto.AlunoId, presencaDto.EventoId, presencaDto.Presente);
                await _presencaRepository.AdicionarPresencaAsync(nova);
            }

            await _presencaRepository.SalvarAsync();

            var evento = await _eventoRepository.BuscarEventoPorIdAsync(presencaDto.EventoId);
            return await MapearParaDTO(existente ?? PresencaEntity.CriarPresenca(presencaDto.AlunoId, presencaDto.EventoId, presencaDto.Presente), evento);
        }

        public async Task<PresencaAlunoDTO> AtualizarPresencaAsync(int id, bool presente)
        {
            var presenca = await _presencaRepository.BuscarPresencaPorIdAsync(id);
            if (presenca == null) throw new KeyNotFoundException("Presença não encontrada");

            presenca.MudarPresenca(presente);
            await _presencaRepository.AtualizarPresencaAsync(presenca);
            await _presencaRepository.SalvarAsync();

            var evento = await _eventoRepository.BuscarEventoPorIdAsync(presenca.EventoId);
            return await MapearParaDTO(presenca, evento);
        }

        private async Task<PresencaAlunoDTO> MapearParaDTO(PresencaEntity presenca, EventoEntity? evento)
        {
            var aluno = await _alunoRepository.BuscarAlunoByIdAsync(presenca.AlunoId);
            var usuario = aluno != null ? await _usuarioRepository.BuscarUsuarioByIdAsync(aluno.UsuarioId) : null;

            return new PresencaAlunoDTO
            {
                Id = presenca.Id,
                AlunoId = presenca.AlunoId,
                Nome = usuario?.Nome ?? "N/A",
                Matricula = aluno?.Matricula ?? 0,
                Presente = presenca.Presente,
                Data = evento?.Inicio ?? DateTime.Now,
                EventoId = presenca.EventoId,
                EventoDescricao = evento?.Descricao ?? string.Empty
            };
        }
    }
}
