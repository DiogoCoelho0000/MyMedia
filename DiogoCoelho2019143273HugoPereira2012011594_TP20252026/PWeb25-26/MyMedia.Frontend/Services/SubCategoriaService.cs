using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.CategoriaDTO.SubCategoria;
using NuGet.Common;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class SubCategoriaService : ISubCategoriaService
    {
        private readonly HttpClient _http;

        public SubCategoriaService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("api");
        }

        public async Task<List<SubCategoriaDTO>> GetAll()
        {
            return await _http
                .GetFromJsonAsync<List<SubCategoriaDTO>>("api/subcategorias")
                ?? new();
        }

        public async Task<List<SubCategoriaDTO>> GetByCategoria(int categoriaId, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            return await _http
                .GetFromJsonAsync<List<SubCategoriaDTO>>($"api/subcategorias/categoria/{categoriaId}")
                ?? new();
        }

        public async Task<HttpResponseMessage> Create(SubCategoriaCreateDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/subcategorias", dto);
            return response;
        }
        public async Task Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/subcategorias/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<SubCategoriaDTO> GetSubCategoriaByID(int subCategoriaId, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                 new AuthenticationHeaderValue("Bearer", token.Trim());
            return await _http
                .GetFromJsonAsync<SubCategoriaDTO>($"api/subcategorias/{subCategoriaId}")
                ?? new();
        }

        public async Task<HttpResponseMessage> Update(int subCategoriaId, SubCategoriaDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());

            var response = await _http.PutAsJsonAsync($"api/subcategorias/{subCategoriaId}", dto);
            //response.EnsureSuccessStatusCode();
            return response;
        }
    }
}
