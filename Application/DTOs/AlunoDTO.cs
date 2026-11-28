
namespace Application.DTOs
{
    public class AlunoDTO
    {
        public int Id { get;  set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Matricula { get; set; }
        public int? TurmaId { get;  set; }
        public TurmaDTO? Turma { get; set; }
        public DateTime? DataDaInscricao { get; set; } = new DateTime();
        public DateTime? DataDaValidadeDaInscricao { get; set; } = new DateTime();
        public EnderecoDTO Endereco { get;  set; } = new EnderecoDTO();

        public Dictionary<string, int> NotasTrabalhos { get;  set; } = new();
        public Dictionary<string, int> NotasMaterias { get; set; } = new();
        public Dictionary<string, int>? NotaExtra { get;  set; }



    }
}
