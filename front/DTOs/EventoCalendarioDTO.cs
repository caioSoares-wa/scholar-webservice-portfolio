using front.Enums;

namespace front.DTOs
{
    public class EventoCalendarioDTO
    {
        public string Descricao { get; set; } = string.Empty;
        public DateTime DataHora { get; set; }
        public TipoEnum Tipo { get; set; }
        
    }
}
