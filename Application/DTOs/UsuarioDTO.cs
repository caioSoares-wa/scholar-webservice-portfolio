
namespace Application.DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;


        public AlunoDTO? Aluno { get; set; }
        public ProfessorDTO? Professor { get; set; }
    }
}
