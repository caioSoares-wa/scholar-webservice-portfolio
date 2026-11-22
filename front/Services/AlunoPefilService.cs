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


        public async Task<int> atualizarTelefone(int numeroNovo)
        {

            return 1;
        }

        public async Task<string> AtualizarEmail(string emailNovo)
        {
            var result = _httpClient.PostAsJsonAsync("api/info/attEmail", emailNovo);



            return "a";
        }

        public async Task atualizarSenha()
        {


        }


    }
}
