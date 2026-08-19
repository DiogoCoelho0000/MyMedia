using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.CategoriaDTO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly HttpClient _http;

        public CategoriaService(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("api");
        }

        public async Task<List<CategoriaDTO>> GetAll(/*string token*/)
        {
            //_http.DefaultRequestHeaders.Authorization =
            //    new AuthenticationHeaderValue("Bearer", token.Trim());
            var result = await _http.GetFromJsonAsync<List<CategoriaDTO>>("api/categorias");
            //Console.WriteLine(result);
            return result;
        }

        public async Task<CategoriaDTO?> GetById(int id, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            return await _http.GetFromJsonAsync<CategoriaDTO>($"api/categorias/{id}");
        }

        public async Task<bool> CreateCategoria(CategoriaCreateDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PostAsJsonAsync("api/categorias", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateCategoria(int id, CategoriaCreateDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PutAsJsonAsync($"api/categorias/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteCategoria(int id, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.DeleteAsync($"api/categorias/{id}");
            return response.IsSuccessStatusCode;
        }

    }
}
