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

        Random rnd = new Random();

        public AdminService(IUsuarioRepository repository, ISenhaHasher senhaHasher)
        {
            _usuarioRepository = repository;
            _senhaHasher = senhaHasher;
        }

        public async Task AtualizarSenha(int id, AlterarSenhaDTO dto)
        {

            if (dto.NovaSenha != dto.ConfirmarSenha)
            {
                throw new Exception("As senhas não conferem.");
            }

            var usuario = await _usuarioRepository.BuscarUsuarioByIdAsync(id);

            if (usuario == null)
            {

                throw new KeyNotFoundException("Usuario não encontrado.");

            }

            if (!_senhaHasher.Verificar(dto.SenhaAtual, usuario.SenhaHash))
            {

                throw new Exception("Credenciais inválidas.");

            }

            usuario.MudarSenha(_senhaHasher.Hash(dto.NovaSenha));

            await _usuarioRepository.AtualizarUsuarioAsync(usuario);
        }

        public async Task<bool> AtualizarUsuario(int id, UsuarioDTO novoUsuario)
        {
            var result = await _usuarioRepository.BuscarUsuarioByIdAsync(id);

            if (string.IsNullOrWhiteSpace(novoUsuario.Senha))
            {
                return false;
            }

            if (result is null)
            {
                return false;
            }
            else
            {
                result.MudarNome(novoUsuario.Nome);
                result.MudarEmail(novoUsuario.Email);
                result.AlterarCargo(novoUsuario.Cargo);
                result.AtivarUsuario();
                result.MudarSenha(_senhaHasher.Hash(novoUsuario.Senha));
                

                await _usuarioRepository.AtualizarUsuarioAsync(result);

                return true;
            }
        }

        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {
            List<UsuarioDTO> usuarios = new List<UsuarioDTO>();

            var usuariosBanco = await _usuarioRepository.BuscarTodosUsuariosAsync();

            foreach (var usuario in usuariosBanco)
            {
                usuarios.Add(new UsuarioDTO() 
                {  
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Cargo = usuario.Cargo,
                });

            }

            return usuarios ;
        }

        public async Task<UsuarioDTO?> BuscarUsuarioPorId(int id)
        {
            var usuarioEntity = await _usuarioRepository.BuscarUsuarioByIdAsync(id);
            if (usuarioEntity == null)
            {
                return null;
            }


            UsuarioDTO user = new UsuarioDTO() {
                Id = usuarioEntity.Id,
                Cargo= usuarioEntity.Cargo,
                Email = usuarioEntity.Email,
                Nome= usuarioEntity.Nome,
            };

            return user;
        }

        public async Task<bool> CadastrarUsuario(LoginDTO login)
        {

            string nome = "usuario" + rnd.NextInt64();

            var novoUsuario = UsuarioEntity.CriarUsuario(nome, login.Email);
            novoUsuario.MudarSenha(_senhaHasher.Hash(login.Senha));


            var result = await _usuarioRepository.FazerCadastroAsync(novoUsuario);

            return result;
        }
        

        public async Task<bool> RemoverUsuarioId(int id)
        {
            var result = await _usuarioRepository.RemoverUsuarioIdAsync(id);
            return result;
        }

        public async Task<bool> VincularUsuario(int id, CargoEnum cargo)
        {
            //verifica se o enum passado é valido
            if (!Enum.IsDefined(cargo))
            {
                throw new Exception("Cargo inválido.");
            }


            var result = await _usuarioRepository.BuscarUsuarioByIdAsync(id);

            if (result is null)
            {
                return false;
            }

            result.AlterarCargo(cargo);
            await _usuarioRepository.AtualizarUsuarioAsync(result);
            return true ;
        }
    }
}
