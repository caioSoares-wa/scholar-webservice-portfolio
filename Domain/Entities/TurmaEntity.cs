using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class TurmaEntity
    {
        public int Id { get; private set; }
        public int ProfessorId { get; private set; }
        public int NumeroSala { get; private set; }
       



        private TurmaEntity() { }

        public static TurmaEntity CriarTurma(int numero)
        {

            return new TurmaEntity()
            {
                NumeroSala = numero,
                
            };
        }

        public void AlterarNumeroDaSala(int novoNumero)
        {
            NumeroSala = novoNumero;
        }
    }
}
