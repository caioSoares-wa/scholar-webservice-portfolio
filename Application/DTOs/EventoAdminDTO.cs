using Domain.Enums;

namespace Application.DTOs
{
    public class EventoAdminDTO
    {
        public int Id { get; set; }
        public int TurmaId { get; set; }
        public string TurmaNome { get; set; } = string.Empty;
        public int ProfessorId { get; set; }
        public string ProfessorNome { get; set; } = string.Empty;
        public MateriaEnum? Materia { get; set; }
        public TipoEventoEnum TipoEvento { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }
    }
}
