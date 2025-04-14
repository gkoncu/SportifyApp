using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Sportify.WebMVC.Services
{
    public class AuthHeaderHandler (IHttpContextAccessor _httpContextAccessor) : DelegatingHandler
    {

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = CookieService.GetToken(_httpContextAccessor.HttpContext!);
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
