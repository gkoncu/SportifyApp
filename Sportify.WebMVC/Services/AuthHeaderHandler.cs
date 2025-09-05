using System.Net.Http.Headers;

namespace Sportify.WebMVC.Services
{
    public sealed class AuthHeaderHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Headers.Authorization is not null)
                return base.SendAsync(request, cancellationToken);

            var ctx = httpContextAccessor.HttpContext;
            if (ctx is null)
                return base.SendAsync(request, cancellationToken);

            string? token = CookieService.GetToken(ctx);

            if (string.IsNullOrWhiteSpace(token))
            {
                token = ctx.Request.Cookies["access_token"]
                     ?? ctx.Request.Cookies["jwt"];
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
