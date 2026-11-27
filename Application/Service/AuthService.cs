using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;
using System.Net;


namespace Application.Service
{
    public class AuthService : IAuthService
    {
        //injeção de dependencia do usuario e do senha hasher
        public readonly IUsuarioRepository _usuarioRepository;
        public readonly ISenhaHasher _senhaHasher;

        public AuthService(IUsuarioRepository usuario, ISenhaHasher senha) {
            _usuarioRepository = usuario;
            _senhaHasher = senha;
        }


        //preparando o cadastro
        public async Task FazerCadastro (string email,string senha)
        {
            //verifica se algum dos dois é nulo de algum jeito
            if (email == null || senha == null)
            {
                throw new ArgumentNullException("Email ou senha Inválidos.");
            }

            senha = _senhaHasher.Hash(senha);

            //manda quem o UsuarioRepository os parametros
            await _usuarioRepository.FazerCadastroAsync(email,senha);

        }

        public async Task<UsuarioDTO> FazerLogin(string email, string senha)
        {

            
            var usuarioBanco = await _usuarioRepository.BuscarUsuarioAsync(email);

            if (usuarioBanco == null || !_senhaHasher.Verificar(senha, usuarioBanco.SenhaHash) )
            {
                throw new Exception("Email ou senha inválidos.");
            }
            else
            {
            email = email.Trim().ToLower();

                

                    

                        UsuarioDTO usuario = new UsuarioDTO();

                        if (usuarioBanco.Aluno != null)
                        {
                            usuario.Cargo = "Aluno";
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
                                Nome = usuarioBanco.Aluno.Nome,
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
                            usuario.Nome = usuarioBanco.Aluno.Nome;
                        

                            return usuario;

                        }
                        else if(usuarioBanco.Professor != null)
                        {
                            usuario.Id = usuarioBanco.Id;
                            usuario.Cargo = "Professor";
                            usuario.Aluno = null;
                            usuario.Professor = new ProfessorDTO() 
                            {
                               Nome = usuarioBanco.Professor.Nome,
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
                        


                            return usuario;
                        }
                        else
                        {
                            throw new Exception("Não encontrado.");
                        }



                }

            }



        }

    }

