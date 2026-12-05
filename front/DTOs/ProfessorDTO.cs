namespace front.DTOs
{
    public class ProfessorDTO
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<TurmaDTO> TurmasResponsaveis { get; set; } = new();

        public int TotalAlunos { get; set; }
        public int TotalTurmas { get; set; }
        public List<Pendencia> Pendencias { get; set; } = new List<Pendencia>();
        public Dictionary<DateOnly, List<EventoCalendarioDTO>> EventoCalendario { get; set; } = new();

    }
}
