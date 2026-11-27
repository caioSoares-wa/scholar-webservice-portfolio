using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AlunoEntity
    {
        public int Id { get; private set; }
        public int UsuarioId { get; set; }
        public int Matricula { get; set; }
        public int? TurmaId { get; private set; }
        public TurmaEntity? Turma { get; set; }
        public DateTime DataDaInscricao { get; set; } = new DateTime();
        public DateTime DataDaValidadeDaInscricao { get; set; } = new DateTime();
        public EnderecoVO Endereco { get; private set; } 

        public Dictionary<string, int> NotasTrabalhos { get; private set; }
        public Dictionary<string, int> NotasMaterias { get; private set; }
        public Dictionary<string, int>? NotaExtra { get; private set; } 

        

        private AlunoEntity() { }


        public AlunoEntity(int matr)
        {

            this.Matricula = matr;  
            DataDaInscricao = DateTime.UtcNow;

        }

      
        public void AtualizarEndereco(string logradouro,string complemento,string bairro, string cep)
        {
            this.Endereco = new EnderecoVO(logradouro,complemento,bairro,cep);
        }

     
        

       
    }
}
