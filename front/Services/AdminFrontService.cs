using front.DTOs;
using front.Enums;
using System.Net.Http.Json;

namespace front.Services
{
    public class AdminFrontService
    {

        private readonly HttpClient _httpClient;


        public AdminFrontService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {
            var result = await _httpClient.GetFromJsonAsync<List<UsuarioDTO>>("api/admin/pegar-usuarios");

            if (result == null)
            {
                throw new Exception("Sem Usuários.");
            }

            return result;
        }

        

        public async Task VincularUsuarioCargo (int idUsuario, CargoEnum cargo )
        {

            var result = await _httpClient.PostAsJsonAsync($"api/admin/vincular-usuario/{idUsuario}",cargo);
            result.EnsureSuccessStatusCode();
        }

        public async Task RemoverUsuarioID(int idUsuario)
        {
            var result = await _httpClient.DeleteAsync($"api/admin/remover-usuario/{idUsuario}");

            result.EnsureSuccessStatusCode();
        }

        
        public async Task CadastrarUsuario(LoginDTO loginDTO)
        {
            var result = await _httpClient.PostAsJsonAsync("api/admin/cadastrar-usuario", loginDTO);

            result.EnsureSuccessStatusCode();
        }


        public async Task<UsuarioDTO> AtualizarUsuario(int idUsuario,UsuarioDTO novoUsuario)
        {

            var result = await _httpClient.PutAsJsonAsync($"api/admin/atualizar-usuario/{idUsuario}",novoUsuario );

            result.EnsureSuccessStatusCode();

            var usuarioAtualizado = await result.Content.ReadFromJsonAsync<UsuarioDTO>();

            if (usuarioAtualizado == null)
            {
                throw new Exception("Erro ao obter os dados do usuário atualizado.");
            }

            return usuarioAtualizado;
               
        }

    }
}
