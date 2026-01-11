using System.Net.Http.Headers;

namespace FormGenerator.Client.Services
{
    public class RoleHeaderHandler : DelegatingHandler
    {
        private readonly RoleService _roleService;

        public RoleHeaderHandler(RoleService roleService)
        {
            _roleService = roleService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(_roleService.CurrentRole))
            {
                request.Headers.Add("X-Role", _roleService.CurrentRole);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
