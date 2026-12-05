using front.Enums;

namespace front.DTOs
{
    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public CargoEnum Cargo { get; set; }


        public AlunoDTO? Aluno { get; set; }
        public ProfessorDTO? Professor { get; set; }

    }
}
