using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

using Domain.Repositories;


namespace Application.Service
{
    public class AdminService : IAdminService
    {

        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ISenhaHasher _senhaHasher;

        public AdminService(IUsuarioRepository repository, ISenhaHasher senhaHasher )
        {
            _usuarioRepository = repository;
            _senhaHasher = senhaHasher;
        }

        public async Task AtualizarSenha(int id, AlterarSenhaDTO dto)
        {

            if (dto.NovaSenha !=  dto.ConfirmarSenha )
            {
                throw new Exception("As senhas não conferem.");
            }

            var usuario = await _usuarioRepository.BuscarUsuarioByIdAsync(id);

            if (usuario == null)
            {

                throw new Exception("Usuario não encontrado.");

            }

            if (!_senhaHasher.Verificar(dto.SenhaAtual, usuario.SenhaHash ))
            {

                throw new Exception("Credenciais inválidas.");
                
            }

            usuario.MudarSenha(dto.NovaSenha);

            await _usuarioRepository.SalvarAsync();
        }

        public async Task<bool> AtualizarUsuario(int id, UsuarioDTO novoUsuario)
        {


            var novoU = UsuarioEntity.CriarUsuario(novoUsuario.Nome,novoUsuario.Email);

            if (novoU.Aluno != null)
            {
                if (novoUsuario.Aluno == null)
                {
                    throw new Exception("Por favor insira um aluno válido.");
                }
               
                novoU.DefinirComoAluno(AlunoEntity.CriarAluno(novoUsuario.Aluno.Matricula));
            }

            var usuario = await _usuarioRepository.AtualizarUsuarioAsync(id,novoU);

            return true;

        }

        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {

            var usuariosbanco = await _usuarioRepository.BuscarTodosUsuariosAsync();


            List<UsuarioDTO> usuarios = new List<UsuarioDTO>();

            foreach (var usuario in usuariosbanco)
            {

                if (usuario.Aluno != null)
                {
                    UsuarioDTO aluno = new UsuarioDTO()
                    {


                        Aluno = new AlunoDTO()
                        {
                            UsuarioId = usuario.Id,
                            Id = usuario.Aluno.UsuarioId,
                            TurmaId = usuario.Aluno.TurmaId,
                            DataDaInscricao = usuario.Aluno.DataDaInscricao,
                            NotaExtra = usuario.Aluno.NotaExtra,
                            DataDaValidadeDaInscricao = usuario.Aluno.DataDaValidadeDaInscricao,
                            Endereco = new EnderecoDTO() { Bairro = usuario.Aluno.Endereco.Bairro, CEP = usuario.Aluno.Endereco.CEP, Complemento = usuario.Aluno.Endereco.Complemento, Logradouro = usuario.Aluno.Endereco.Logradouro },
                            NotasMaterias = usuario.Aluno.NotasMaterias,
                            NotasTrabalhos = usuario.Aluno.NotasTrabalhos,
                            Matricula = usuario.Aluno.Matricula,
                            Turma = new TurmaDTO()
                            {
                                Id = usuario.Aluno.Turma.Id,
                                NumeroSala = usuario.Aluno.Turma.NumeroSala,
                                ProfessorId = usuario.Aluno.Turma.ProfessorId
                            },
                        },
                        Cargo = Application.Enums.CargoEnum.ALUNO,
                        Nome = usuario.Nome,
                        Id = usuario.Id,
                        Professor = null

                    };

                    usuarios.Add(aluno);

                }
                else if (usuario.Professor != null)
                {
                    UsuarioDTO professor = new UsuarioDTO()
                    {

                        Id = usuario.Id,
                        Cargo = Application.Enums.CargoEnum.PROFESSOR,
                        Professor = new ProfessorDTO()
                        {
                            UsuarioId = usuario.Id,
                            Id = usuario.Professor.Id,
                            TurmasResponsaveis = usuario.Professor.TurmasResponsaveis.Select(t => new TurmaDTO
                            {
                                Id = t.Id,
                                NumeroSala = t.NumeroSala,
                                ProfessorId = t.ProfessorId,

                            }).ToList(),


                        }

                    };


                    usuarios.Add(professor);
                }
                else
                {
                    UsuarioDTO usuarioNaoVinculado = new UsuarioDTO()
                    {

                        Id = usuario.Id,
                        Aluno = null,
                        Professor = null,
                        Nome = usuario.Nome,
                        Email = usuario.Email,
                        

                    };

                    usuarios.Add(usuarioNaoVinculado);
                }


            }
                return usuarios;
        }

        public async Task <bool> RemoverUsuarioId(int id)
        {
           
            var result = await _usuarioRepository.RemoverUsuarioIdAsync(id);

            return result;
        }

        public async Task<bool> VincularUsuario(int id, Application.Enums.CargoEnum cargo)
        {

            Domain.Enums.CargoEnum cargoEnum;

            switch (cargo)
            {
                case Application.Enums.CargoEnum.PROFESSOR:
                    cargoEnum = Domain.Enums.CargoEnum.PROFESSOR;
                    break;
                case Application.Enums.CargoEnum.ALUNO:
                    cargoEnum = Domain.Enums.CargoEnum.ALUNO;
                    break;
                case Application.Enums.CargoEnum.ADMIN:
                    cargoEnum = Domain.Enums.CargoEnum.ADMIN;
                    break;

                default:
                    throw new Exception("Cargo Inválido.");
            }
           


            var result = await _usuarioRepository.VincularUsuarioAsync(id, cargoEnum);


            return result;
        }
    }
}
