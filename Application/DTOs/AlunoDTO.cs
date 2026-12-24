
namespace Application.DTOs
{
    public class AlunoDTO
    {
        public int Id { get;  set; }
        public int UsuarioId { get;  set; }
        public int Matricula { get;  set; }
        public int? TurmaId { get;  set; }
        public DateTime? DataDaInscricao { get;  set; }
        public DateTime? DataDaValidadeDaInscricao { get;  set; }

        public string Logradouro { get;  set; } = string.Empty;
        public string Complemento { get;  set; } = string.Empty;
        public string Bairro { get;  set; } = string.Empty;
        public string CEP { get;  set; } = string.Empty;


    }
}
