using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;


namespace Application.Service
{
    public class AuthService : IAuthService
    {
        public readonly IUsuarioRepository _usuarioRepository;

        public AuthService(IUsuarioRepository usuario) {
            _usuarioRepository = usuario;
        }

        public async Task<UsuarioDTO> FazerLogin(LoginDTO login)
        {
            var usuarioBanco = await _usuarioRepository.BuscarUsuarioAsync(login.Email);

            if (usuarioBanco == null)
            {
                throw new Exception("Email ou senha inválidos.");
            }
            else
            {

                //Mudar pra BCRIPT depois
                if (login.Senha != usuarioBanco.SenhaHash )
                {
                    throw new Exception("Email ou senha inválidos.");
                }
                else
                {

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
}
