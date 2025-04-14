namespace Sportify.WebMVC.Services
{
    public static class CookieService
    {
        public static void StoreToken(HttpContext httpContext, string token)
        {
            httpContext.Response.Cookies.Append("access_token", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddHours(1)
            });
        }

        public static string? GetToken(HttpContext httpContext)
        {
            httpContext.Request.Cookies.TryGetValue("access_token", out var token);
            return token;
        }
    }
}
