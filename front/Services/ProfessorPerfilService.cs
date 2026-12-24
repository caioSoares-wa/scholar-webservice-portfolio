using front.DTOs;
using System.Net.Http.Json;

namespace front.Services
{
    public class ProfessorPerfilService
    {

        private readonly HttpClient _httpClient;

        public ProfessorPerfilService(HttpClient http)
        {
            _httpClient = http;
        }

        public async Task<ProfessorDTO?> PegarInfo()
        {
            var info =await  _httpClient.GetFromJsonAsync<ProfessorDTO>("api/professor/eu");

            if (info == null)
            {
                return null;
            }

            return info;
        }

    }
}
