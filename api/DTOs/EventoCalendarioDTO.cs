using api.DTOs;
using api.Enums;

namespace api.DTO
{
    public class EventoCalendarioDTO
    {
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public TipoEnum Tipo { get; set; }
        
    }
}
