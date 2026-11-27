using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class UsuarioEntity
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;   
 
        public AlunoEntity? Aluno { get; set; }
        public ProfessorEntity? Professor { get; set; }

    }
}
