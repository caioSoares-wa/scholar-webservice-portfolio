using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public  class PresencaEntity
    {
        public int Id { get;private set; }
        public int EventoId { get;private set;}
        public int AlunoId { get;private set; }
        public bool Presente { get; private set; }

        private PresencaEntity() { }

        public static PresencaEntity CriarPresenca(int alunoId, int EventoId, bool presente)
        {
            if (alunoId < 0 || EventoId < 0)
            {
                throw new Exception("Verifique os IDs e tente de novo.");
            }


            return new PresencaEntity() {
                AlunoId = alunoId,
                EventoId = EventoId,
                Presente = presente
            
            };
        }


        public void MudarPresenca(bool presenca) {
            if (presenca == Presente)
            {
                throw new Exception("Valor igual.");
            }

            Presente = presenca;
        }


    }
}
