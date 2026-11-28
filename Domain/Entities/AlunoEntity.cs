using Domain.ValueObjects;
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
        public TurmaEntity? Turma { get; private set; }
        public DateTime? DataDaInscricao { get; private set; } 
        public DateTime? DataDaValidadeDaInscricao { get; private set; } 
        public EnderecoVO Endereco { get; private set; } 

        public Dictionary<string, int> NotasTrabalhos { get; private set; } = new();
        public Dictionary<string, int> NotasMaterias { get; private set; } = new();
        public Dictionary<string, int>? NotaExtra { get; private set; } = new();

        

        private AlunoEntity() { }


        public static AlunoEntity CriarAluno(int matricula)
        {

            

            return new AlunoEntity()
            {
                Matricula = matricula,
             

            };

        }

        

        public void AlterarMatricula(int novaMatricula)
        {

            Matricula = novaMatricula;
        }


        public void AtualizarEndereco(string logradouro,string complemento,string bairro, string cep)
        {
            this.Endereco = new EnderecoVO(logradouro,complemento,bairro,cep);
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


        public void AdicionarNotasTrabalho(string descricao, int nota)
        {
            if (string.IsNullOrWhiteSpace(descricao) || descricao == null)
            {
                throw new Exception("Adicione uma descrição.");
            }

            if (nota == 0 || nota < 0)
            {
                throw new Exception("Adicione uma nota válida.");
            }

            NotasTrabalhos.Add(descricao,nota);
        }

        public void AdicionarNotasMaterias(string descricao, int nota)
        {
            if (descricao == null ||string.IsNullOrWhiteSpace(descricao) )
            {
                throw new Exception("Adicione uma descrição.");
            }

            if (nota == 0 || nota < 0)
            {
                throw new Exception("Adicione uma nota válida.");
            }

            NotasMaterias.Add(descricao, nota);
        }

        public void AdicionarNotasExtras(string descricao, int nota)
        {
            if (descricao.IsWhiteSpace() || descricao == null)
            {
                throw new Exception("Adicione uma descrição.");
            }

            if (nota == 0 || nota < 0)
            {
                throw new Exception("Adicione uma nota válida.");
            }

            NotaExtra?.Add(descricao, nota);
        }


        public void MudarEndereco( EnderecoVO novoEndereco)
        {

            if (novoEndereco == null)
            {
                throw new Exception("Endereço não pode ser nulo.");
            }
            Endereco = novoEndereco;
        }
    }
}
