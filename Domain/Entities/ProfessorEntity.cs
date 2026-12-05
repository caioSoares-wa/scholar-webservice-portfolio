using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ProfessorEntity
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }



        private ProfessorEntity()
        {   
        }


        public static ProfessorEntity CriarProfessor(int idUsuario)
        {
            if (idUsuario < 0  || idUsuario == 0)
            {
                throw new Exception("Id inválido.");
            }
            return new ProfessorEntity() {
            UsuarioId = idUsuario
            };
        } 




      
     
    }
}
