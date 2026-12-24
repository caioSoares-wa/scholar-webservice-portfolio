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


      
        

    }
}
