using Application.Interfaces;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Repositories
{
    public class SenhaHasher : ISenhaHasher
    {
        public string Hash(string senha)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(senha);
        }

        public bool Verificar(string senha, string hash)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(senha,hash);
        }

    }
}
