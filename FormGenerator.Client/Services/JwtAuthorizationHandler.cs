using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Microsoft.AspNetCore.Components;

namespace FormGenerator.Client.Services
{
    public class JwtAuthorizationHandler : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorage;
        private readonly IServiceProvider _serviceProvider;

        public JwtAuthorizationHandler(ILocalStorageService localStorage, IServiceProvider serviceProvider)
        {
            _localStorage = localStorage;
            _serviceProvider = serviceProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var roleService = _serviceProvider.GetRequiredService<RoleService>();
                var newToken = await roleService.RefreshToken();

                if (!string.IsNullOrEmpty(newToken))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    response.Dispose();
                    response = await base.SendAsync(request, cancellationToken);
                }
                else
                {
                    // Refresh başarısız, kullanıcıyı logout yap ve login sayfasına yönlendir
                    await roleService.Logout();
                    var navigationManager = _serviceProvider.GetRequiredService<NavigationManager>();
                    navigationManager.NavigateTo("/login", true);
                }
            }

            return response;
        }
    }
}
