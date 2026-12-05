using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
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
                    var turma = new TurmaDTO();

                    if (usuario.Aluno.Turma != null)
                    {
                       turma.Id = usuario.Aluno.Turma.Id;
                       turma.NumeroSala = usuario.Aluno.Turma.NumeroSala;
                       turma.ProfessorId = usuario.Aluno.Turma.ProfessorId;
                    }
                    else
                    {
                        turma = new TurmaDTO();
                    }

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
                            Turma = turma
                        },
                        Cargo = usuario.Cargo,
                        Nome = usuario.Nome,
                        Email = usuario.Email,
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
                        Nome = usuario.Nome,
                        Email= usuario.Email,
                        Cargo = usuario.Cargo,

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
                        Cargo = usuario.Cargo,
                        

                    };

                    usuarios.Add(usuarioNaoVinculado);
                }


            }
                return usuarios;
        }

            public async Task<bool> CadastrarUsuario(LoginDTO login)
            {
                var usuarioCadastrado = await _usuarioRepository.BuscarUsuarioAsync(login.Email);

                if (usuarioCadastrado != null)
                {
                    return false;
                }
                else
                {

                    var result = await _usuarioRepository.FazerCadastroAsync(login.Email,login.Senha, null);

                     return result;

                }



            }

        public async Task <bool> RemoverUsuarioId(int id)
        {
           
            var result = await _usuarioRepository.RemoverUsuarioIdAsync(id);

            return result;
        }

        public async Task<bool> VincularUsuario(int id, CargoEnum cargo)
        {

            CargoEnum cargoEnum;

            switch (cargo)
            {
                case CargoEnum.PROFESSOR:
                    cargoEnum = CargoEnum.PROFESSOR;
                    break;
                case CargoEnum.ALUNO:
                    cargoEnum = CargoEnum.ALUNO;
                    break;
                case CargoEnum.ADMIN:
                    cargoEnum = CargoEnum.ADMIN;
                    break;

                default:
                    throw new Exception("Cargo Inválido.");
            }
           


            var result = await _usuarioRepository.VincularUsuarioAsync(id, cargoEnum);


            return result;
        }
    }
}
