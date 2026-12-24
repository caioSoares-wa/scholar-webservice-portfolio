namespace Application.DTOs
{
    public class PresencaAlunoDTO
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Matricula { get; set; }
        public bool Presente { get; set; }
        public DateTime Data { get; set; }
        public int EventoId { get; set; }
        public string EventoDescricao { get; set; } = string.Empty;
    }
}
