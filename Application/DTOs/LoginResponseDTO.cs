using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs
{
    public class LoginResponseDTO
    {
        public int Id { get; set; }
        public CargoEnum Cargo { get; set; }
        public string Token { get; set; } = string.Empty;

        public AlunoDTO? Aluno { get; set; }
        public ProfessorDTO? Professor { get; set; }

    }
}
