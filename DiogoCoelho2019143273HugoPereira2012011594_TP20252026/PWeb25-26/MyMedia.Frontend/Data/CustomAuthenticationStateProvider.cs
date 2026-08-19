using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Maui.Storage;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MyMedia.Frontend.Data
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());
        private readonly object _sync = new();
        private Task<AuthenticationState>? _cachedAuthStateTask;

        public CustomAuthenticationStateProvider()
        {
            _cachedAuthStateTask = null;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_cachedAuthStateTask != null)
                return await _cachedAuthStateTask;

            try
            {
                var token = await SecureStorage.Default.GetAsync("token");
                if (string.IsNullOrWhiteSpace(token))
                    return new AuthenticationState(_anonymous);

                var user = CreateClaimsPrincipalFromJwt(token);
                var state = new AuthenticationState(user);
                SetCachedState(state);
                return state;
            }
            catch
            {
                return new AuthenticationState(_anonymous);
            }
        }

        public async Task MarkUserAsAuthenticated(string token)
        {
            // Guarda o token em SecureStorage
            await SecureStorage.Default.SetAsync("token", token);

            var user = CreateClaimsPrincipalFromJwt(token);
            var authState = new AuthenticationState(user);
            SetCachedState(authState);

            NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
        }

        public async Task InitializeFromSecureStorageAsync()
        {
            try
            {
                var token = await SecureStorage.Default.GetAsync("token");
                if (!string.IsNullOrWhiteSpace(token))
                {
                    var user = CreateClaimsPrincipalFromJwt(token);
                    var state = new AuthenticationState(user);
                    SetCachedState(state);
                    NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
                }
            }
            catch
            {
                // falha silenciosa
            }
        }

        public async Task MarkUserAsLoggedOut()
        {
            // Remove token
            SecureStorage.Default.Remove("token");

            var state = new AuthenticationState(_anonymous);
            SetCachedState(state);
            NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
        }

        private ClaimsPrincipal CreateClaimsPrincipalFromJwt(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);

            var claims = token.Claims.ToList();

            // Normaliza roles
            var roleClaims = token.Claims
                .Where(c => string.Equals(c.Type, "role", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(c.Type, "roles", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Value)
                .Distinct()
                .ToList();

            foreach (var role in roleClaims)
            {
                // Corrige case: primeira letra maiúscula, resto minúsculo
                var normalizedRole = char.ToUpper(role[0]) + role.Substring(1).ToLower();
                if (!claims.Any(c => c.Type == ClaimTypes.Role && c.Value == normalizedRole))
                    claims.Add(new Claim(ClaimTypes.Role, normalizedRole));
            }

            // Garante claim de Name
            if (!claims.Any(c => c.Type == ClaimTypes.Name))
            {
                var emailClaim = claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Email ||
                    c.Type.EndsWith("/emailaddress", StringComparison.OrdinalIgnoreCase));

                if (emailClaim != null)
                    claims.Add(new Claim(ClaimTypes.Name, emailClaim.Value));
            }

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role));
        }

        private void SetCachedState(AuthenticationState state)
        {
            lock (_sync)
            {
                _cachedAuthStateTask = Task.FromResult(state);
            }
        }
    }
}
