using front.DTOs;
using System.Collections.Generic;

namespace api.DTOs
{
    public class InfoAlunoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Trabalhos { get; set; }
        public int DiasAteAProximaProva { get; set; }
        public int Presenca { get; set; }
        public List<AulasDTO> ProximasAulas { get; set; } = new List<AulasDTO>();
        public List<AulasDTO>? AtividadesPendentes { get; set; }
        public Dictionary<DateOnly, List<EventoCalendarioDTO>> EventoCalendario { get; set; } = new();
    }
}
