

namespace Application.DTOs
{
    public class ProfessorDTO
    {
        public int Id { get;  set; }
        public int UsuarioId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<TurmaDTO> TurmasResponsaveis { get; set; } = new();

    }
}
