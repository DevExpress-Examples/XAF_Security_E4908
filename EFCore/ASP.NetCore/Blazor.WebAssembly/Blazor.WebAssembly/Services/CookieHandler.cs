using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Blazor.WebAssembly.Services {
    public class CookieHandler : DelegatingHandler {
        private static string? _antiforgeryToken;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            var path = request.RequestUri!.AbsolutePath;
            if (path.Contains("/Authentication/Log")) {
                _antiforgeryToken = null;
            }
            else if (path.Contains("/odata/")) {
                _antiforgeryToken ??= await GetAntiforgeryTokenAsync(request.RequestUri, cancellationToken);
                request.Headers.Add("RequestVerificationToken", _antiforgeryToken);
            }
            return await base.SendAsync(request, cancellationToken);
        }

        private async Task<string?> GetAntiforgeryTokenAsync(Uri requestUri, CancellationToken cancellationToken) {
            using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(requestUri, "/api/Authentication/AntiforgeryToken"));
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            using var response = await base.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(cancellationToken) : null;
        }
    }
}
