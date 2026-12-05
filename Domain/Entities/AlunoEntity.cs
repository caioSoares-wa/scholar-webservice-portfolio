using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class AlunoEntity
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }
        public int Matricula { get; private set; }
        public int? TurmaId { get; private set; }
        public DateTime? DataDaInscricao { get; private set; } 
        public DateTime? DataDaValidadeDaInscricao { get; private set; }

        public string Logradouro { get;private set; } = string.Empty;
        public string Complemento { get; private set; } = string.Empty;
        public string Bairro { get; private set; } = string.Empty;
        public string CEP { get; private set; } = string.Empty;



        private AlunoEntity() { }


        public static AlunoEntity CriarAluno(int matricula, int usuarioID)
        {
            if (usuarioID <= 0)
            {
                throw new Exception("Id do usuário inválido.");
            }

            var dataAgora = DateTime.UtcNow;

            return new AlunoEntity()
            {
                Matricula = matricula,
                DataDaInscricao = dataAgora,
                UsuarioId = usuarioID,

            };

        }


       
        

        public void AlterarMatricula(int novaMatricula)
        {

            Matricula = novaMatricula;
        }


        
        public void AlterarTurmaId(int id)
        {
            TurmaId = id;
        }

        public void AlterarDataDeInscricao(DateTime novaData)
        {
            DataDaInscricao = novaData;
        }
        public void AlterarDataDaValidadeDeInscricao(DateTime novaData)
        {
            DataDaValidadeDaInscricao = novaData;
        }


      

        public void MudarLogradouro( string novoLogradouro)
        {
            if (string.IsNullOrWhiteSpace(novoLogradouro))
            {
                throw new Exception("Insira um valor válido.");
            }

            Logradouro = novoLogradouro;
        }
        public void MudarComplemento(string novoComplemento)
        {
            if (string.IsNullOrWhiteSpace(novoComplemento))
            {
                throw new Exception("Insira um valor válido.");
            }

            Complemento = novoComplemento;
        }
        public void MudarBairro(string novoBairro)
        {
            if (string.IsNullOrWhiteSpace(novoBairro))
            {
                throw new Exception("Insira um valor válido.");
            }

            Bairro = novoBairro;
        }
        public void MudarCEP(string novoCEP)
        {

            if (string.IsNullOrWhiteSpace(novoCEP))
            {
                throw new Exception("Insira um valor válido.");
            }

            CEP = novoCEP;
        }



    }
}
