using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ProfessorEntity
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }
        public List<TurmaEntity?> TurmasResponsaveis { get; private set; } = new();



        private ProfessorEntity()
        {
        }


        public static ProfessorEntity CriarProfessor()
        {




            return new ProfessorEntity() { };
        } 


        public void AdicionarTurmaResponsavel(TurmaEntity turma)
        {

            if (turma == null)
            {
                throw new Exception("Insira uma turma válida.");
            }

            TurmasResponsaveis.Add(turma);
        }


        public void AdicionarTurmasResponsaveis(List<TurmaEntity> turmas)
        {

            if (turmas == null || turmas.Count == 0  )
            {
                throw new Exception("Insira turmas válidas.");
            }

            foreach (var t in turmas)
            {
                TurmasResponsaveis.Add(t);
            }
        }
     
    }
}
