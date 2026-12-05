using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class NotaEntity
    {
        public int Id { get; private set; }

        public int AlunoId { get; private set; }
        public int EventoId { get; private set; }
        public MateriaEnum Materia { get; private set; }
        public TipoNotaEnum TipoNota { get; private set; }
        public string Descricao { get; private set; }
        public int Valor { get; private set; }
        public int ValorMaximo { get; private set; }
        public DateTime Data { get; private set; }





        private NotaEntity() { }


        public static NotaEntity CriarNota(int alunoNota, int eventoNota, MateriaEnum materiaDaNota, TipoNotaEnum tipoDeNota, int valor, int valorMaximo, DateTime data, string descricao)
        {


            if (data < DateTime.UtcNow)
            {
                throw new Exception("Data inválida.");
            }

            if (valorMaximo < valor || valor < 0)
            {
                throw new Exception("Valores inválidos.");
            }


            if (alunoNota < 0 || eventoNota < 0)
            {
                throw new Exception("Id's inválidos.");
            }

            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new Exception("Descrição inválida");
            }


            return new NotaEntity() {
                AlunoId = alunoNota,
                EventoId = eventoNota,
                Data = data,
                Descricao = descricao,
                Materia = materiaDaNota,
                TipoNota = tipoDeNota,
                Valor = valor,
                ValorMaximo = valorMaximo,

            };

        }


        public void MudarAlunoId(int novoAlunoId){
            if(novoAlunoId < 0)
            {
                throw new Exception("Id não pode ser negativo.");
            }

            AlunoId = novoAlunoId;
        
        }
        public void MudarEventoId(int novoEventoId) {
            if (novoEventoId< 0)
            {
                throw new Exception("Id não pode ser negativo.");
            }
            EventoId = novoEventoId;

        }

        public void MudarTipoDeNota(TipoNotaEnum novoTipo) {
            if (novoTipo == TipoNota )
            {
                throw new Exception($"Nota já é do tipo {novoTipo}");
            }

            TipoNota = novoTipo;
        }
        public void MudarDescricao(string descricaoNova) {

            if (string.IsNullOrWhiteSpace(descricaoNova))
            {
                throw new Exception("Descrição inválida.");
            }

            Descricao = descricaoNova;
        }
        public void MudarValorDaNota(int notaNova) {
            if (notaNova < 0 || notaNova > ValorMaximo)
            {
                throw new Exception("Nota inválida.");
            }
        
            Valor = notaNova;
        }
        public void MudarValorMaximoDaNota(int notaMaximaNova) {

            if (notaMaximaNova < Valor )
            {
                throw new Exception("Nota maxima não pode ser menor do que a nota.");
            }
            ValorMaximo = notaMaximaNova;
        }
        public void MudarDataDaNota(DateTime dataNova) {

            if (dataNova < DateTime.UtcNow)
            {
                throw new Exception("Data inválida.");
            }
        
            Data = dataNova;
        }
        


    }
}
