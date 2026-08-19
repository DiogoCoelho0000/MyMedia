using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.EncomendaDTO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class EncomendaAdminService : IEncomendaAdminService
    {
        private readonly HttpClient _http;

        public EncomendaAdminService(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("api");
        }

        public void AddToken(string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<EncomendaAdminDTO>> GetAll(string token)
        {
            AddToken(token);
            return await _http.GetFromJsonAsync<List<EncomendaAdminDTO>>("api/admin/encomendas");
        }

        public async Task Confirmar(int id, string token)
        {
            AddToken(token);
            await _http.PostAsync($"api/admin/encomendas/{id}/confirmar", null);
        }

        public async Task Rejeitar(int id, string token)
        {
            AddToken(token);
            await _http.PostAsync($"api/admin/encomendas/{id}/rejeitar", null);
        }

        public async Task Expedir(int id, string token)
        {
            AddToken(token);
            await _http.PostAsync($"api/admin/encomendas/{id}/expedir", null);
        }
    }
}

