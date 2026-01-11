using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;

namespace FormGenerator.Client.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly RoleService _roleService;
        private readonly ILocalStorageService _localStorage;

        public CustomAuthenticationStateProvider(RoleService roleService, ILocalStorageService localStorage)
        {
            _roleService = roleService;
            _localStorage = localStorage;
            _roleService.OnAuthStateChanged += NotifyAuthStateChanged;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (string.IsNullOrEmpty(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
            }

            var identity = new ClaimsIdentity(ParseClaimsFromJwt(token), "jwt");
            var principal = new ClaimsPrincipal(identity);

            // Sync RoleService state if necessary
            if (_roleService.CurrentUser == null)
            {
                var claims = identity.Claims.ToList();
                _roleService.Initialize(new UserSession
                {
                    Token = token,
                    Email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value ?? "",
                    FirstName = claims.FirstOrDefault(c => c.Type == "FirstName")?.Value ?? claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value.Split(' ').FirstOrDefault() ?? "",
                    LastName = claims.FirstOrDefault(c => c.Type == "LastName")?.Value ?? claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value.Split(' ').LastOrDefault() ?? "",
                    Roles = claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList()
                });
            }

            return new AuthenticationState(principal);
        }

        private void NotifyAuthStateChanged()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();
            var payload = jwt.Split('.')[1];

            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            if (keyValuePairs != null)
            {
                foreach (var kvp in keyValuePairs)
                {
                    if (kvp.Value is System.Text.Json.JsonElement element && element.ValueKind == System.Text.Json.JsonValueKind.Array)
                    {
                        foreach (var item in element.EnumerateArray())
                        {
                            claims.Add(new Claim(GetClaimType(kvp.Key), item.ToString()));
                        }
                    }
                    else
                    {
                        claims.Add(new Claim(GetClaimType(kvp.Key), kvp.Value.ToString() ?? ""));
                    }
                }
            }

            return claims;
        }

        private string GetClaimType(string key)
        {
            return key switch
            {
                "role" => ClaimTypes.Role,
                "email" => ClaimTypes.Email,
                "unique_name" => ClaimTypes.Name,
                "nameid" => ClaimTypes.NameIdentifier,
                _ => key
            };
        }

        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}
