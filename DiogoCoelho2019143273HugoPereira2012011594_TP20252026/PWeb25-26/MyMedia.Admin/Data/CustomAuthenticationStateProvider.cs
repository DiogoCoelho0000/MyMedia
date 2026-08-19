using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MyMedia.Admin.Data
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly IJSRuntime _js;
        private readonly ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        private readonly object _sync = new();
        private Task<AuthenticationState>? _cachedAuthStateTask;

        public CustomAuthenticationStateProvider(IJSRuntime js)
        {
            _js = js;
            _cachedAuthStateTask = null;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var cached = _cachedAuthStateTask;
            if (cached != null)
            {
                return await cached;
            }

            try
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", "token");
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new AuthenticationState(_anonymous);
                }

                var claims = ParseClaimsFromJwt(token);
                // explicitly set name and role claim types
                var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
                var user = new ClaimsPrincipal(identity);
                var state = new AuthenticationState(user);
                SetCachedState(state);
                return state;
            }
            catch (InvalidOperationException)
            {
                return new AuthenticationState(_anonymous);
            }
        }

        public Task MarkUserAsAuthenticated(string token)
        {
            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            var user = new ClaimsPrincipal(identity);
            var authState = new AuthenticationState(user);

            SetCachedState(authState);
            NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
            return Task.CompletedTask;
        }

        public async Task InitializeFromBrowserAsync()
        {
            try
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", "token");
                if (!string.IsNullOrWhiteSpace(token))
                {
                    var claims = ParseClaimsFromJwt(token);
                    var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
                    var user = new ClaimsPrincipal(identity);
                    var state = new AuthenticationState(user);
                    SetCachedState(state);
                    NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
                }
            }
            catch
            {
            }
        }

        public void MarkUserAsLoggedOut()
        {
            var state = new AuthenticationState(_anonymous);
            SetCachedState(state);
            NotifyAuthenticationStateChanged(_cachedAuthStateTask!);
        }

        private void SetCachedState(AuthenticationState state)
        {
            lock (_sync)
            {
                _cachedAuthStateTask = Task.FromResult(state);
            }
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);

            // materialize original claims
            var claims = token.Claims.ToList();

            // Normalize role claims into ClaimTypes.Role
            var roleCandidates = token.Claims
                .Where(c => string.Equals(c.Type, "role", StringComparison.OrdinalIgnoreCase)
                         || string.Equals(c.Type, "roles", StringComparison.OrdinalIgnoreCase)
                         || c.Type.EndsWith("/role", StringComparison.OrdinalIgnoreCase)
                         || c.Type.EndsWith("role", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Value)
                .ToList();

            foreach (var role in roleCandidates)
            {
                // avoid duplicates
                if (!claims.Any(c => c.Type == ClaimTypes.Role && c.Value == role))
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }

            // Ensure a Name claim exists (check common JWT name claim types)
            if (!claims.Any(c => c.Type == ClaimTypes.Name))
            {
                var emailClaim = claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Email ||
                    c.Type.EndsWith("/emailaddress", StringComparison.OrdinalIgnoreCase));

                if (emailClaim != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, emailClaim.Value));
                }
            }

            return claims;
        }
    }
}