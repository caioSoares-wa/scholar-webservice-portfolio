using front.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;

namespace front.Services
{
    public class AlunoPefilService
    {
        private readonly HttpClient _httpClient;

        public AlunoPefilService(HttpClient http)
        {
            _httpClient = http;
        }


        public async Task<AlunoDTO?> PegarInfo(string token)
        {



            var result = await _httpClient.GetFromJsonAsync<AlunoDTO>("api/info/aluno/eu");

            if (result == null)
            {
                return null;
            }

            return result;
        }

        public async Task<int> atualizarTelefone(int numeroNovo)
        {

            return 1;
        }

        public async Task<string> AtualizarEmail(string emailNovo)
        {
            var result = _httpClient.PostAsJsonAsync("api/info/atualizar-email", emailNovo);



            return "a";
        }

        public async Task atualizarSenha()
        {


        }


    }
}
