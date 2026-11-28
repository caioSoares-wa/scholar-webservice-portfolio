using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class AlterarSenhaDTO
    {
        public string SenhaAtual { get; set; } = string.Empty;
        public string NovaSenha { get; set; } = string.Empty;
        public string ConfirmarSenha { get; set; } = string.Empty;

    }
}
