using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public  class PresencaEntity
    {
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




        public void MudarIdEvento(int idNovo) {
            if (idNovo < 0 )
            {
                throw new Exception("ID menor do que 0.");
            }

            EventoId = idNovo;
        }
        public void MudarAlunoId(int idNovo) {
            if (idNovo < 0)
            {
                throw new Exception("ID menor do que 0.");
            }
            AlunoId = idNovo;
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
