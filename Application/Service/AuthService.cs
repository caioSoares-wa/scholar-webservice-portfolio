using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;
using Domain.Enums;
using System.Net;
using Domain.Entities;


namespace Application.Service
{
    public class AuthService : IAuthService
    {
        //injeção de dependencia do usuario e do senha hasher
        public readonly IUsuarioRepository _usuarioRepository;
        public readonly ISenhaHasher _senhaHasher;

        public readonly ITokenService _tokenService;



        public AuthService(IUsuarioRepository usuario, ISenhaHasher senha, ITokenService token)
        {
            _usuarioRepository = usuario;
            _senhaHasher = senha;
            _tokenService = token;
        }


      

        //preparando o cadastro
        public async Task FazerCadastroAsync(string email, string senha, string? nome)
        {
            //verifica se algum dos dois é nulo de algum jeito


            if (email == null || senha == null)
            {
                throw new ArgumentNullException("Email ou senha Inválidos.");
            }



            senha = _senhaHasher.Hash(senha);

            //manda quem o UsuarioRepository os parametros
            await _usuarioRepository.FazerCadastroAsync(email, senha, nome);


        }

        public async Task<LoginResponseDTO> FazerLoginAsync(string email, string senha)
        {

            var usuarioBanco = await _usuarioRepository.BuscarUsuarioAsync(email);

            if (usuarioBanco == null || !_senhaHasher.Verificar(senha, usuarioBanco.SenhaHash))
            {
                throw new Exception("Email ou senha inválidos.");

            }
            else
            {
                email = email.Trim().ToLower();

                LoginResponseDTO usuario = new();

                if (usuarioBanco.Aluno != null)
                {
                    usuario.Cargo = CargoEnum.ALUNO;
                    usuario.Aluno = new AlunoDTO()
                    {
                        DataDaInscricao = usuarioBanco.Aluno.DataDaInscricao,
                        DataDaValidadeDaInscricao = usuarioBanco.Aluno.DataDaValidadeDaInscricao,
                        Endereco = new EnderecoDTO()
                        {
                            Bairro = usuarioBanco.Aluno.Endereco.Bairro,
                            CEP = usuarioBanco.Aluno.Endereco.CEP,
                            Complemento = usuarioBanco.Aluno.Endereco.Complemento,
                            Logradouro = usuarioBanco.Aluno.Endereco.Logradouro
                        },
                        Id = usuarioBanco.Aluno.Id,
                        Matricula = usuarioBanco.Aluno.Matricula,
                        Nome = usuarioBanco.Nome,
                        NotaExtra = usuarioBanco.Aluno.NotaExtra,
                        NotasMaterias = usuarioBanco.Aluno.NotasMaterias,
                        NotasTrabalhos = usuarioBanco.Aluno.NotasTrabalhos,
                        Turma = new TurmaDTO()
                        {
                            Id = usuarioBanco.Aluno.Turma.Id,
                            NumeroSala = usuarioBanco.Aluno.Turma.NumeroSala,
                            ProfessorId = usuarioBanco.Aluno.Turma.ProfessorId


                        },



                        TurmaId = usuarioBanco.Aluno.TurmaId,
                        UsuarioId = usuarioBanco.Aluno.UsuarioId
                    };
                    usuario.Id = usuarioBanco.Id;
                    usuario.Professor = null;

                    usuario.Token = _tokenService.GerarToken(usuarioBanco);


                    return usuario;

                }
                else if (usuarioBanco.Professor != null)
                {
                    usuario.Id = usuarioBanco.Id;
                    usuario.Cargo = CargoEnum.PROFESSOR;
                    usuario.Aluno = null;
                    

                    usuario.Professor = new ProfessorDTO()
                    {
                        Nome = usuarioBanco.Nome,
                        Id = usuarioBanco.Professor.Id,
                        TurmasResponsaveis = usuarioBanco.Professor.TurmasResponsaveis.Select(t =>
                        new TurmaDTO
                        {
                            Id = t.Id,
                            NumeroSala = t.NumeroSala,
                            ProfessorId = t.ProfessorId
                        }).ToList(),
                        UsuarioId = usuarioBanco.Id
                        
                    };

                    usuario.Token = _tokenService.GerarToken(usuarioBanco) ;



                    return usuario;
                }
                else if(usuarioBanco.Cargo == CargoEnum.ADMIN)
                {
                    return new LoginResponseDTO() {
                        Id = usuarioBanco.Id,
                        Cargo = CargoEnum.ADMIN,
                        Aluno = null,
                        Professor=null,
                        Token = _tokenService.GerarToken(usuarioBanco)
                        
                    
                    };

                }
                else if (usuarioBanco.Aluno == null && usuarioBanco.Professor == null)
                {

                    return new LoginResponseDTO()
                    {
                        Id = usuarioBanco.Id,
                        Aluno = null,
                        Professor = null,
                        Cargo = CargoEnum.NAOLISTADO,
                        Token = _tokenService.GerarToken(usuarioBanco)

                    };

                }
                else
                {
                    throw new Exception("Verifique as suas credenciais e tente novamente!");
                }



            }

        }



    }

}

