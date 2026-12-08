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

            return true;
        }

        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {


            return new List<UsuarioDTO>() ;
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
