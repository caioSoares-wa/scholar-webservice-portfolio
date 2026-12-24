using Application.DTOs;
using Application.Interfaces;
using Domain.Repositories;
using Domain.Enums;
using Application.Exceptions;



namespace Application.Service
{
    public class AuthService : IAuthService
    {
        //injeção de dependencia do usuario e do senha hasher
        public readonly IUsuarioRepository _usuarioRepository;
        public readonly IAlunoRepository _alunoRepository;

        public readonly IProfessorRepository _professorRepository;
        public readonly ISenhaHasher _senhaHasher;

        public readonly ITokenService _tokenService;



        public AuthService(IUsuarioRepository usuario, ISenhaHasher senha, ITokenService token, IAlunoRepository aluno, IProfessorRepository professor)
        {
            _usuarioRepository = usuario;
            _senhaHasher = senha;
            _tokenService = token;
            _professorRepository = professor;
            _alunoRepository = aluno;

        }


     

        public async Task<LoginResponseDTO> FazerLoginAsync(string email, string senha)
        {

            var result = await _usuarioRepository.BuscarUsuarioPorEmailAsync(email);

            if (result is null)
            {
                throw new InvalidCredentials("Email ou senha não conferem.");
            }

            if (!_senhaHasher.Verificar(senha, result.SenhaHash))
            {

                throw new InvalidCredentials("Email ou senha não conferem.");
            }


            var token = _tokenService.GerarToken(result);


            if (result.Cargo  == CargoEnum.ALUNO)
            {

                var aluno = await _alunoRepository.BuscarAlunoByUsuarioIdAsync(result.Id);

                if (aluno is null)
                {
                    throw new NotFoundException("Aluno não encontrado.");
                }

                AlunoDTO alunoResponse = new AlunoDTO() 
                {
                    Id = aluno.Id,
                    DataDaInscricao = aluno.DataDaInscricao,
                    DataDaValidadeDaInscricao = aluno.DataDaValidadeDaInscricao,
                    Bairro = aluno.Bairro,
                    CEP = aluno.CEP,
                    Complemento = aluno.Complemento,
                    Logradouro = aluno.Logradouro,
                    Matricula = aluno.Matricula,
                    TurmaId = aluno.TurmaId,
                    UsuarioId = aluno.UsuarioId  

                };


                LoginResponseDTO retornar = new LoginResponseDTO()
                {
                    Aluno = alunoResponse,
                    Cargo = result.Cargo,
                    Id = result.Id,
                    Professor = null,
                    Token = token
                };

                return retornar;
            }else if (result.Cargo == CargoEnum.PROFESSOR)
            {

                var professor = await _professorRepository.BuscarProfessorPorIdUsuarioAsync(result.Id);

                if (professor is null)
                {
                    throw new NotFoundException("Professor não encontrado.");
                }

                ProfessorDTO professorResponse = new ProfessorDTO()
                {
                    Id = professor.Id,
                    UsuarioId = professor.UsuarioId
                };

                LoginResponseDTO retornar = new LoginResponseDTO()
                {
                    Id = result.Id,
                    Aluno = null,
                    Cargo = result.Cargo,
                    Professor = professorResponse,
                    Token = token


                };

                return retornar;

            }
            else if (result.Cargo == CargoEnum.ADMIN)
            {

                return new LoginResponseDTO()
                {
                    Cargo = result.Cargo,
                    Aluno = null,
                    Professor = null,
                    Id = result.Id,
                    Token = token

                };
            }
            else
            {
                throw new Exception("Usuário não listado");

            }



        }



    }

}

