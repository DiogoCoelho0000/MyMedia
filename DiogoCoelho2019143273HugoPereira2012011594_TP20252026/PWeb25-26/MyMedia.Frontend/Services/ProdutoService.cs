using Humanizer;
using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.ProdutoDTO;
using NuGet.Common;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly HttpClient _http;

        public ProdutoService(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient("api");
        }

        public async Task<List<ProdutoDTO>> GetAll()
        {
            return await _http.GetFromJsonAsync<List<ProdutoDTO>>("api/produtos");
        }

        public async Task<ProdutoDTO?> GetById(int id)
        {
            return await _http.GetFromJsonAsync<ProdutoDTO>($"api/produtos/{id}");
        }
        public async Task<List<ProdutoDTO>> GetByCategoria(int categoriaId)
        {
            return await _http.GetFromJsonAsync<List<ProdutoDTO>>($"api/produtos/categoria/{categoriaId}");
        }
        public async Task<bool> Create(ProdutoCreateDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PostAsJsonAsync("api/produtos", dto);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> ToggleAtivo(int id, string token){
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PostAsync($"api/produtos/toggleativo/{id}", null);
            return response.IsSuccessStatusCode;
        }
        
        public async Task<bool> Update(int id, ProdutoCreateDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PutAsJsonAsync($"api/produtos/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<HttpResponseMessage> Delete(int id, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.DeleteAsync($"api/produtos/{id}");
            return response;
        }

        public async Task<List<ProdutoDTO>> GetByFornecedor(string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            return await _http.GetFromJsonAsync<List<ProdutoDTO>>($"api/produtos/fornecedor/meus");
        }

        public async Task<bool> CreateFornecedor(ProdutoCreateDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _http.PostAsJsonAsync("api/produtos/fornecedor", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Aprovar(int id, AprovarProdutoDTO dto, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());

            var response = await _http.PutAsJsonAsync($"api/produtos/{id}/aprovar", dto);
            return response.IsSuccessStatusCode;
        }
        public async Task TornarInvisivel(int id, string token)
        {
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());


            var response = await _http.PutAsync(
                $"api/produtos/{id}/invisivel",
                null
            );

            response.EnsureSuccessStatusCode();
        }

        public async Task<ProdutoDTO?> GetProdutoDestaque(int categoriaId)
        {
            try
            {
                var response = await _http.GetAsync($"api/produtos/destaque/{categoriaId}");
                if (!response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NoContent)
                    return null;

                return await response.Content.ReadFromJsonAsync<ProdutoDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro GetProdutoDestaque: " + ex.Message);
                return null;
            }
        }
    }
}
