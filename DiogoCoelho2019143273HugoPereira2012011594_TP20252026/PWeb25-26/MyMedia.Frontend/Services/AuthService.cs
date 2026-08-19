using MyMedia.Frontend.Interfaces;
using MyMedia.Shared.Data.DTO.AutenticacaoDTO;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MyMedia.Frontend.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public string? Token { get; private set; }

        public AuthService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("api");
        }

        public async Task<AuthResponseDTO?> Login(LoginDTO loginDto)
        {
            // Envia o DTO para a API
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", loginDto);

            if (!response.IsSuccessStatusCode)
                return null;

            // Lê a resposta como AuthResponseDTO
            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
            if (result == null || string.IsNullOrEmpty(result.Token))
                return null;

            // Configura o token no header Authorization para chamadas futuras
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.Token);

            return result;
        }

        public Task Logout()
        {
            Token = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
            return Task.CompletedTask;
        }

        public async Task<AuthResponseDTO> Register(RegisterDTO registerDto)
        {
            // Envia o DTO para a API
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", registerDto);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<AuthResponseDTO>();
            if (result == null || string.IsNullOrEmpty(result.Token))
                return null;

            return result;
        }
    }
}
