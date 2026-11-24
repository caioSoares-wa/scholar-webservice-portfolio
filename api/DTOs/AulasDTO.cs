using api.DTOs;
using Domain.Enums;

namespace api.DTO
{
    public class AulasDTO
    {
        public DateTime Data { get; set; }
        public MateriaEnum Materia { get; set; }
        public List<NotasDTO> Notas { get; set; } = new();
        public int IdProfessor { get; set; }
    }
}
