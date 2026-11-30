using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class TurmaEntity
    {
        public int Id { get; private set; }
        public int NumeroSala { get; private set; }
        public int? ProfessorId { get; private set; }
        public List<AlunoEntity> Alunos { get; private set; } = new();


        private TurmaEntity() { }

        public static TurmaEntity CriarTurma(int numero, int idProfessorResponsavel)
        {
         
            return new TurmaEntity() 
            {
                NumeroSala = numero,
                ProfessorId = idProfessorResponsavel,
                
            };



        }


        public void AlterarNumeroDaSala(int novoNumero)
        {
            NumeroSala = novoNumero;
        }

        public void VincularProfessorNaTurma(int idProfessor)
        {
            ProfessorId = idProfessor;
        }


        public void AdicionarAlunoTurma(AlunoEntity aluno)
        {

            if (aluno == null)
            {
                throw new Exception("Adicione um aluno válido.");
            }

            Alunos.Add(aluno);
            
        }

        public void AdicionarAlunosTurma(List<AlunoEntity> alunos)
        {


            if (  alunos == null || alunos.Count == 0)
            {
                throw new ArgumentException("Insira algum aluno.");
            }
            

            foreach (var a in alunos)
            {
                AdicionarAlunoTurma (a);
            }
        }


        public void RemoverAlunoTurma(int id)
        {
            
           var aluno = Alunos.FirstOrDefault(a => a.Id == id);


            if (aluno == null)
            {
                throw new Exception("Aluno não encontrado.");
            }


            Alunos.Remove(aluno); 
        }


        public void RemoverProfessorTurma()
        {
            ProfessorId = null;
        }
    }
}
