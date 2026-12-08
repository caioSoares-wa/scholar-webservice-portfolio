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
        public bool Ativo { get; private set; }
        public CargoEnum Cargo { get; private set; } 


        private UsuarioEntity() { }

        
        public static UsuarioEntity CriarUsuario(string nome, string email)
        {

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
            {
                throw new Exception("Metodo não suporta valores nulos!");
            }

            return new UsuarioEntity() 
            {
                Nome = nome,
                Email = email,
                Ativo = true,
                
            
            };

        }

        public void MudarEmail(string email)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                Email = email.Trim();
            }
            else
            {
                throw new Exception("Email inválido.");
            }
        }

        public void DeixarInativo()
        {
            if (Ativo == false)
            {
                throw new Exception("Usuário já esta inativo.");
            }

            Ativo = false;
        }

        public void AtivarUsuario()
        {
            if (Ativo == true)
            {
                throw new Exception("Usuário já esta ativo.");
            }

            Ativo = true;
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
