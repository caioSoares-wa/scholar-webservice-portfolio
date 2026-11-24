

using api.DTO;
using api.DTOs;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/info/")]
    public class InfoController : ControllerBase
    {

        [HttpGet]
        [Route("professor/{id}")]
        public async Task<IActionResult> BuscarInfoProfessor([FromRoute] int id)
        {
            var professor = new InfoProfessorDTO() {
                Id = id,
                Nome = "pericles",
                Pendencias = new List<Pendencia> {
                    new Pendencia { Id = 1, Descricao="Fazer 0 jão calar a boca", IdAluno=null , IdProfessor= 1 },
                    new Pendencia { Id = 1, Descricao="Levar a Maria Alice na diretoria", IdAluno=null , IdProfessor= 1 },
                    new Pendencia { Id = 1, Descricao="Agendar reunião com a Gilma", IdAluno=null , IdProfessor= 1 },
                },
                TotalAlunos = 100,
                TotalTurmas = 4


            };

            return Ok(professor);
        }





        [HttpGet]
        [Route("aluno/{id}")]
        public async Task<IActionResult> BuscarInfoAluno([FromRoute] int id)
        {

            var aluno = new InfoAlunoDTO()
            {
                Id = id,
                Nome = "Bruna",
                DiasAteAProximaProva = 15,
                Presenca = 80,
                ProximasAulas = new List<AulasDTO>
                {  new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Arte },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Filosofia },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.EducacaoFisica },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Biologia },
                },
                AtividadesPendentes = new List<AulasDTO>
                {  new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Matematica },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Quimica },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.Sociologia },
                    new AulasDTO{Data = DateTime.UtcNow, IdProfessor=1,Materia=MateriaEnum.EducacaoFisica },
                },
                Trabalhos = 6,
                EventoCalendario = new Dictionary<DateOnly, List<DTO.EventoCalendarioDTO>>
                {
                    [new DateOnly(2026,11,20)] = new List<EventoCalendarioDTO>
                    {
                        new (){ Descricao="descrição de um evento", Tipo = Enums.TipoEnum.Aula, DataHora = new DateTime(2026, 11, 20, 8, 0, 0) },
                        new(){Descricao="descrição de um evento parte 2",Tipo = Enums.TipoEnum.Entrega, DataHora= new DateTime(2026,11,20,10,0,0)}
                    },
                    [new DateOnly(2026,11,21)] = new List<EventoCalendarioDTO>
                    {
                        new(){Descricao="descrição de um evento parte 3",Tipo = Enums.TipoEnum.Entrega, DataHora= new DateTime(2026,11,21,14,0,0)},
                        new(){Descricao="descrição de um evento parte 4",Tipo = Enums.TipoEnum.Prova, DataHora= new DateTime(2026,11,21,17,0,0)},
                        new(){Descricao="descrição de um evento parte 5",Tipo = Enums.TipoEnum.Reuniao, DataHora= new DateTime(2026,11,21,20,0,0)}
                    }





                },
                

        
            };


            return Ok(aluno);
        }


    }
}

