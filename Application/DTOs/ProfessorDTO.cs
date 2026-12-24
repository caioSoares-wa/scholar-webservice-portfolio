

using Domain.Enums;

namespace Application.DTOs
{
    public class ProfessorDTO
    {
        public int Id { get;  set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get;  set; } = string.Empty;
        public List<TurmaDTO> TurmasResponsaveis { get; set; } = new();
        public List<EventoDTO> EventosProfessor { get; set; } = new();

        public int DiasAteOProximoEvento { get; set; }
        public int EventosHoje { get; set; }

    }
}
