using front.DTOs;
using System.Collections.Generic;
namespace api.DTOs


{
    public class InfoProfessorDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int TotalAlunos { get; set; }
        public int TotalTurmas { get; set; }
        public List<Pendencia> Pendencias { get; set; } = new List<Pendencia>();
        public Dictionary<DateOnly, List<EventoCalendarioDTO>> EventoCalendario { get; set; } = new();


    }
}
