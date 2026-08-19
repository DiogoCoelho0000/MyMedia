using System.Net.Http.Json;
using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.EncomendaDTO;

namespace MyMedia.Frontend.Services
{
    public class EncomendaService : IEncomendaService
    {
        private readonly HttpClient _http;

        public EncomendaService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<EncomendaDTO>> GetAll()
        {
            return await _http.GetFromJsonAsync<List<EncomendaDTO>>("api/encomendas");
        }

        public async Task<EncomendaDTO?> GetById(int id)
        {
            return await _http.GetFromJsonAsync<EncomendaDTO>($"api/encomendas/{id}");
        }

        public async Task<bool> AtualizarEstado(int id, string novoEstado)
        {
            var response = await _http.PutAsJsonAsync($"api/encomendas/{id}/estado", new { Estado = novoEstado });
            return response.IsSuccessStatusCode;
        }
    }
}
