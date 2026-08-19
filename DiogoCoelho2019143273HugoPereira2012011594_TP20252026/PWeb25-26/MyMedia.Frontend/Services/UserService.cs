using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.AutenticacaoDTO;
using MyMedia.Shared.Data.DTO.UtilizadorDTO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        //public UserService(HttpClient http)
        //{
        //    _http = http;
        //}
        public UserService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("api");
        }

        public async Task<List<UserDTO>> GetAll(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token.Trim());

            return await _httpClient.GetFromJsonAsync<List<UserDTO>>("api/users") ?? new();
        }
        public async Task<UserDTO?> GetById(string id)
        {
            return await _httpClient.GetFromJsonAsync<UserDTO>($"api/users/{id}");
        }

        public async Task<bool> AddRole(string userId, string role, string token)
        {

            var response = await _httpClient.PostAsJsonAsync($"api/users/{userId}/roles/add", new { Role = role });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveRole(string userId, string role, string token)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/users/{userId}/roles/remove", new { Role = role });
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AtivarUser(string userID,string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token.Trim());
            var response = await _httpClient.PutAsJsonAsync($"api/users/ativar/{userID}", (object?)null);
            return response.IsSuccessStatusCode;
        }
    }
}
