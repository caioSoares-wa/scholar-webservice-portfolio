using Domain.Enums;

namespace Application.DTOs
{
    public class AlunoComNotasDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Matricula { get; set; }
        public List<NotaResumoDTO> Notas { get; set; } = new();
    }

    public class NotaResumoDTO
    {
        public string Materia { get; set; } = string.Empty;
        public double Media { get; set; }
        public int QtdAvaliacoes { get; set; }
    }

    public class NotaAdminDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public int EventoId { get; set; }
        public MateriaEnum Materia { get; set; }
        public TipoNotaEnum TipoNota { get; set; }
        public int Nota { get; set; }
        public int NotaMaxima { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string ProfessorNome { get; set; } = string.Empty;
        public DateTime DataLancamento { get; set; }
    }
}
