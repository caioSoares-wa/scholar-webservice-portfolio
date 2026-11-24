using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.ValueObjects
{
    public class EnderecoVO
    {
        
        public string Logradouro { get; private set; } 
        public string Complemento { get; private set; }
        public string Bairro { get; set; }
        public string CEP { get; set; }

        private EnderecoVO()
        {

        }

        public EnderecoVO( string log, string compl , string bairro, string cep) {
        
            this.Logradouro = log;
            this.Complemento = compl;
            this.Bairro = bairro;
            this.CEP = cep;
        }

    }
}
