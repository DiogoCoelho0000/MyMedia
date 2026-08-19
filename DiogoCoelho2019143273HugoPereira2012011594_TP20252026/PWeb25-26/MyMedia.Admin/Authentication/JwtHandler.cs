using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Net.Http.Headers;

namespace MyMedia.Admin.Authentication
{
    public class JwtHandler : DelegatingHandler
    {
        private readonly ProtectedLocalStorage _localStorage;
        private string? _token;

        public JwtHandler(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Console.WriteLine("JwtHandler: Sending request to " + request.RequestUri);
            if (_token == null)
            {
                try
                {
                    var result = await _localStorage.GetAsync<string>("token");
                    _token = result.Success ? result.Value : null;
                }
                catch (InvalidOperationException)
                {
                    
                }
            }

            if (!string.IsNullOrEmpty(_token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
               
            }
            Console.WriteLine("JwtHandler: Added Authorization header with token: " + (_token != null ? "****" : "null"));
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
