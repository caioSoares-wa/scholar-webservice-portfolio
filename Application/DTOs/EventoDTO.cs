using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;


namespace Application.DTOs
{
    public class EventoDTO
    {
        public int Id { get;  set; }
        public int TurmaId { get;  set; }
        public int ProfessorId { get;  set; }

        public MateriaEnum? Materia { get;  set; }
        public TipoEventoEnum TipoEvento { get;  set; }

        public string Descricao { get;  set; } = string.Empty;

        public DateTime Inicio { get;  set; }
        public DateTime Fim { get;  set; }

    }
}
