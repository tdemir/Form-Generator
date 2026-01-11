using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using FormGenerator.Shared;

namespace FormGenerator.Client.Services
{
    public class RoleService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        public event Action? OnAuthStateChanged;

        public UserSession? CurrentUser { get; private set; }
        public string? CurrentRole => CurrentUser?.Roles.FirstOrDefault();

        public RoleService(IHttpClientFactory httpClientFactory, ILocalStorageService localStorage)
        {
            _httpClient = httpClientFactory.CreateClient("FormGenerator.Auth");
            _localStorage = localStorage;
        }

        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            if (result != null && result.Success && !string.IsNullOrEmpty(result.Token))
            {
                await _localStorage.SetItemAsync("authToken", result.Token);
                await _localStorage.SetItemAsync("refreshToken", result.RefreshToken);
                CurrentUser = new UserSession
                {
                    Email = result.Email ?? "",
                    FirstName = result.FirstName ?? "",
                    LastName = result.LastName ?? "",
                    Roles = result.Roles,
                    Token = result.Token
                };
                OnAuthStateChanged?.Invoke();
            }

            return result ?? new LoginResponse { Success = false, Message = "Unknown error" };
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            await _localStorage.RemoveItemAsync("refreshToken");
            CurrentUser = null;
            OnAuthStateChanged?.Invoke();
        }

        public async Task<string?> RefreshToken()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            var refreshToken = await _localStorage.GetItemAsync<string>("refreshToken");

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(refreshToken))
                return null;

            var response = await _httpClient.PostAsJsonAsync("api/auth/refresh", new TokenModel
            {
                AccessToken = token,
                RefreshToken = refreshToken
            });

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            if (result != null && result.Success && !string.IsNullOrEmpty(result.Token))
            {
                await _localStorage.SetItemAsync("authToken", result.Token);
                await _localStorage.SetItemAsync("refreshToken", result.RefreshToken);
                
                if (CurrentUser != null)
                {
                    CurrentUser.Token = result.Token;
                }
                
                return result.Token;
            }

            return null;
        }

        public void Initialize(UserSession session)
        {
            CurrentUser = session;
        }
    }

    public class UserSession
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public string Token { get; set; } = string.Empty;
    }
}
