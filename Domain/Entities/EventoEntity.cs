using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class EventoEntity
    {
        public int Id { get; private set; }
        public int TurmaId { get; private set; }
        public int ProfessorId { get; private set; }

        public MateriaEnum? Materia { get; private set; }
        public TipoEventoEnum TipoEvento { get; private set; }

        public string Descricao { get; private set; } = string.Empty;

        public DateTime Inicio { get; private set; }
        public DateTime Fim { get;private set; }

        private EventoEntity()
        {

        }


        public static EventoEntity CriarEvento(int turmaIdEvento , int professorIdResponsavel , TipoEventoEnum tipoDoEvento, MateriaEnum? materia , string desc,DateTime inicio, DateTime fim)
        {
            if (tipoDoEvento == TipoEventoEnum.AULA || tipoDoEvento == TipoEventoEnum.PROVA || tipoDoEvento == TipoEventoEnum.ENTREGA)
            {

                if (materia == null)
                {
                    throw new Exception($"O tipo de evento {tipoDoEvento} precisa de uma matéria.");

                }


            }

            if (string.IsNullOrWhiteSpace(desc))
            {
                throw new Exception("Descrição inválida.");
            }

            if (fim < inicio)
            {
                throw new Exception("Datas inválidas.");
            }



            return new EventoEntity() { 
                TurmaId = turmaIdEvento,
                ProfessorId = professorIdResponsavel,
                TipoEvento = tipoDoEvento,
                Materia = materia,
                Descricao = desc,
                Inicio = inicio,
                Fim = fim
            
            };
        }

        public void MudarTurmaId(int id)
        {
            if (id < 0)
            {
                throw new Exception("Id inválido.");
            }

            TurmaId = id;

        }
        public void MudarProfessorId(int id)
        {
            if (id < 0 )
            {
                throw new Exception("Id inválido");
            }

            ProfessorId = id;

        }

        public void MudarMateria(MateriaEnum materiaEnum)
        {
            if (materiaEnum == Materia)
            {
                throw new Exception("Selecione uma matéria válida.");
            }

            Materia = materiaEnum;
        }
        public void MudarTipoEvento(TipoEventoEnum tipo)
        {
            if (tipo == TipoEvento)
            {
                throw new Exception("Selecione um tipo de evento válido");
            }
            TipoEvento = tipo;
        }
        public void MudarDescricao(string desc)
        {
            if (string.IsNullOrWhiteSpace(desc))
            {
                throw new Exception("Descrição inválida");
            }

            Descricao = desc;
        }
        public void MudarDataDeInicio(DateTime data)
        {
            // O formulário trabalha com data/hora local (MudDatePicker).
            // A regra Fim >= Inicio é validada no EventoAdminService.
            Inicio = data;
        }
        public void MudarDataFinal(DateTime data)
        {
            if (data < Inicio)
            {
                throw new Exception("Data inválida.");
            }

            Fim = data;
        }


    }
}
