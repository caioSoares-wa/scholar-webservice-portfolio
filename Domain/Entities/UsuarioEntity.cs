using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class UsuarioEntity
    {
        public int Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string SenhaHash { get; private set; } = string.Empty;   

        public CargoEnum Cargo { get; private set; } 
       
 
        public AlunoEntity? Aluno { get; private set; }
        public ProfessorEntity? Professor { get; private set; }


        private UsuarioEntity() { }

        
        public static UsuarioEntity CriarUsuario(string nome, string email)
        {

            if (nome == null || email == null)
            {
                throw new Exception("Metodo não suporta valores nulos!");
            }

            return new UsuarioEntity() 
            {
                Nome = nome,
                Email = email,
                
            
            };

        }

        public void DefinirComoAluno(AlunoEntity aluno)
        {
            if ( Professor != null)
            {
                throw new InvalidOperationException("Usuário já é professor.");
            }

            Aluno = aluno;
      
        }

        public void DefinirComoProfessor(ProfessorEntity professor)
        {
            if (Aluno != null)
            {
                throw new InvalidOperationException("Usuário já é aluno.");
            }

            Professor = professor;
        }

        public void MudarNome(string novoNome)
        {
            if (string.IsNullOrWhiteSpace(novoNome))
            {
                throw new Exception("Insira um nome válido");
            }
            Nome=novoNome;
        }

        public void MudarSenha(string senhaHash)
        {
            if (string.IsNullOrWhiteSpace(senhaHash))
            {
                throw new Exception("Senha inválida");
            }


            if (senhaHash == SenhaHash)
            {
                throw new Exception("Senha inválida.");
            }

            SenhaHash = senhaHash;

        }

        public void AlterarCargo(CargoEnum cargo)
        {
            if (cargo == Cargo )
            {
                throw new Exception("Insira um cargo válido.");
            }

            Cargo = cargo;
        }

    }
}
