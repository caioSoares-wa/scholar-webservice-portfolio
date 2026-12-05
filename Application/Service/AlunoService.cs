
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Service
{
    public class AlunoService : IAlunoService
    {
        private readonly IUsuarioRepository _usuarioService;

        public AlunoService(IUsuarioRepository service)
        {

        }



        public async Task<AlunoDTO> BuscarAlunoAsync(int Id)
        { 
           var usuarioBanco = await _usuarioService.BuscarUsuarioByIdAsync(Id);

            if (usuarioBanco == null)
            {
                throw new Exception("Usuario não encotnrado!");
            }

            if (usuarioBanco.Aluno == null)
            {
                throw new Exception("O Id informado não é ALUNO"  );
            }
            else
            {
                TurmaDTO turma = new TurmaDTO();

                if ( usuarioBanco.Aluno.Turma != null)
                {
                    turma.Id = usuarioBanco.Aluno.Turma.Id;
                    turma.NumeroSala = usuarioBanco.Aluno.Turma.NumeroSala;
                    turma.ProfessorId = usuarioBanco.Aluno.Turma.ProfessorId;

                }


                AlunoDTO aluno = new AlunoDTO()
                {
                    Id = usuarioBanco.Id,
                    Nome = usuarioBanco.Nome,
                    Matricula = usuarioBanco.Aluno.Matricula,
                    DataDaInscricao = usuarioBanco.Aluno.DataDaInscricao,
                    DataDaValidadeDaInscricao = usuarioBanco.Aluno.DataDaValidadeDaInscricao,
                    Endereco =  new EnderecoDTO()
                    {
                        Bairro = usuarioBanco.Aluno.Endereco.Bairro,
                        CEP = usuarioBanco.Aluno.Endereco.CEP,
                        Logradouro = usuarioBanco.Aluno.Endereco.Logradouro,
                        Complemento = usuarioBanco.Aluno.Endereco.Complemento,
                    },
                    NotaExtra = usuarioBanco.Aluno.NotaExtra,
                    NotasMaterias = usuarioBanco.Aluno.NotasMaterias,
                    NotasTrabalhos = usuarioBanco.Aluno.NotasTrabalhos,
                    Turma = turma,
                    TurmaId = usuarioBanco.Aluno.TurmaId,
                    UsuarioId = usuarioBanco.Aluno.UsuarioId,
                 



                };

                return aluno;

            }




        }


    }
}
