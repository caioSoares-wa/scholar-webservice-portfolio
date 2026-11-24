using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface ISenhaHasher
    {
        string Hash(string senha);
        bool Verificar(string senha, string hash);
    }
}
