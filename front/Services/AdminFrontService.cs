using front.DTOs;
using front.Enums;
using front.StateContainers;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace front.Services
{
    public class AdminFrontService
    {
        private readonly HttpClient _httpClient;
        private readonly UsuarioStateContainer _stateContainer;

        public AdminFrontService(HttpClient httpClient, UsuarioStateContainer usuarioState)
        {
            _httpClient = httpClient;
            _stateContainer = usuarioState;
        }

        private void ConfigurarToken()
        {
            if (string.IsNullOrWhiteSpace(_stateContainer.Token))
                throw new Exception("Token de autenticação inválido.");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _stateContainer.Token);
        }

        // ===== USUÁRIOS =====
        public async Task<List<UsuarioDTO>> BuscarTodosUsuarios()
        {
            ConfigurarToken();
            var resposta = await _httpClient.GetAsync("api/admin/usuarios");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<UsuarioDTO>>() ?? [];
        }

        public async Task CadastrarUsuario(LoginDTO loginDTO)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PostAsJsonAsync("api/admin/usuario", loginDTO);
            await GarantirSucesso(resposta);
        }

        public async Task RemoverUsuarioID(int idUsuario)
        {
            ConfigurarToken();
            var resposta = await _httpClient.DeleteAsync($"api/admin/usuario/{idUsuario}");
            await GarantirSucesso(resposta);
        }

        public async Task VincularUsuarioCargo(int idUsuario, CargoEnum cargo)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PostAsJsonAsync(
                $"api/admin/vincular-usuario/{idUsuario}", cargo);
            await GarantirSucesso(resposta);
        }

        public async Task<UsuarioDTO?> BuscarUsuarioPorId(int id)
        {
            ConfigurarToken();
            var resposta = await _httpClient.GetAsync($"api/admin/usuario/{id}");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<UsuarioDTO>();
        }

        // ===== EVENTOS / CALENDÁRIO =====
        public async Task<ResultadoPaginacaoDTO<EventoAdminDTO>> BuscarEventos(DateTime? inicio = null, DateTime? fim = null, int page = 1 , int pageSize = 10)
        {
            ConfigurarToken();


            var query = new List<string> {
                $"page={page}",
                $"pageSize={pageSize}"
            };


            if (inicio.HasValue)
            {
                query.Add($"inicio={inicio.Value:yyyy-MM-dd}");
            }

            if (fim.HasValue)
            {
                query.Add($"fim={fim.Value:yyyy-MM-dd}");
            }

            var resposta = await _httpClient.GetAsync($"api/admin/eventos?{string.Join("&",query)}");

            await GarantirSucesso(resposta);

            return await resposta.Content.ReadFromJsonAsync<ResultadoPaginacaoDTO<EventoAdminDTO>>()
                ?? new ResultadoPaginacaoDTO<EventoAdminDTO>();
        }

        public async Task<EventoAdminDTO> CriarEvento(EventoAdminDTO evento)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PostAsJsonAsync("api/admin/eventos", evento);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<EventoAdminDTO>() ?? throw new Exception("Erro ao criar evento");
        }

        public async Task<EventoAdminDTO> AtualizarEvento(int id, EventoAdminDTO evento)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PutAsJsonAsync($"api/admin/eventos/{id}", evento);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<EventoAdminDTO>() ?? throw new Exception("Erro ao atualizar evento");
        }

        public async Task RemoverEvento(int id)
        {
            ConfigurarToken();
            var resposta = await _httpClient.DeleteAsync($"api/admin/eventos/{id}");
            await GarantirSucesso(resposta);
        }

        // ===== NOTAS =====
        public async Task<List<AlunoComNotasDTO>> BuscarNotasTodosAlunos()
        {
            ConfigurarToken();
            var resposta = await _httpClient.GetAsync("api/admin/notas");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<AlunoComNotasDTO>>() ?? [];
        }

        public async Task<List<NotaAdminDTO>> BuscarNotasAluno(int alunoId)
        {
            ConfigurarToken();
            var resposta = await _httpClient.GetAsync($"api/admin/notas/aluno/{alunoId}");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<NotaAdminDTO>>() ?? [];
        }

        public async Task<NotaAdminDTO> CriarNota(NotaAdminDTO nota)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PostAsJsonAsync("api/admin/notas", nota);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<NotaAdminDTO>() ?? throw new Exception("Erro ao criar nota");
        }

        public async Task<NotaAdminDTO> AtualizarNota(int id, NotaAdminDTO nota)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PutAsJsonAsync($"api/admin/notas/{id}", nota);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<NotaAdminDTO>() ?? throw new Exception("Erro ao atualizar nota");
        }

        public async Task RemoverNota(int id)
        {
            ConfigurarToken();
            var resposta = await _httpClient.DeleteAsync($"api/admin/notas/{id}");
            await GarantirSucesso(resposta);
        }

        // ===== PRESENÇA =====
        public async Task<List<PresencaAlunoDTO>> BuscarPresencaTodos(DateTime? data = null)
        {
            ConfigurarToken();
            var qs = data.HasValue ? $"?data={data.Value:yyyy-MM-dd}" : "";
            var resposta = await _httpClient.GetAsync($"api/admin/presenca{qs}");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<PresencaAlunoDTO>>() ?? [];
        }

        public async Task<PresencaAlunoDTO> MarcarPresenca(PresencaAlunoDTO presenca)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PostAsJsonAsync("api/admin/presenca", presenca);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<PresencaAlunoDTO>() ?? throw new Exception("Erro ao marcar presença");
        }

        public async Task<PresencaAlunoDTO> AtualizarPresenca(int id, bool presente)
        {
            ConfigurarToken();
            var resposta = await _httpClient.PutAsJsonAsync($"api/admin/presenca/{id}", presente);
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<PresencaAlunoDTO>() ?? throw new Exception("Erro ao atualizar presença");
        }

        private static async Task GarantirSucesso(HttpResponseMessage resposta)
        {
            if (resposta.IsSuccessStatusCode) {
                return;
            }

            var corpo = await resposta.Content.ReadAsStringAsync();

            throw new Exception(string.IsNullOrWhiteSpace(corpo)
                ? $"Erro {(int)resposta.StatusCode}: {resposta.ReasonPhrase}"
                : corpo);
        }
    }
}