// using System.Security.Claims;
// using System.Text.Encodings.Web;
// using FormGenerator.Shared;
// using Microsoft.AspNetCore.Authentication;
// using Microsoft.Extensions.Options;

// namespace FormGenerator.Server.Handlers
// {
//     public class MockAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
//     {
//         public MockAuthHandler(
//             IOptionsMonitor<AuthenticationSchemeOptions> options,
//             ILoggerFactory logger,
//             UrlEncoder encoder)
//             : base(options, logger, encoder)
//         {
//         }

//         protected override Task<AuthenticateResult> HandleAuthenticateAsync()
//         {
//             // Read role from Header for simple mock implementation
//             if (!Request.Headers.TryGetValue("X-Role", out var roleValues))
//             {
//                 return Task.FromResult(AuthenticateResult.NoResult());
//             }

//             var role = roleValues.ToString();
//             if (string.IsNullOrEmpty(role))
//             {
//                 return Task.FromResult(AuthenticateResult.NoResult());
//             }

//             var claims = new[] {
//                 new Claim(ClaimTypes.Name, "Test User"),
//                 new Claim(ClaimTypes.Role, role)
//             };
            
//             var identity = new ClaimsIdentity(claims, "Mock");
//             var principal = new ClaimsPrincipal(identity);
//             var ticket = new AuthenticationTicket(principal, "Mock");

//             return Task.FromResult(AuthenticateResult.Success(ticket));
//         }
//     }
// }
