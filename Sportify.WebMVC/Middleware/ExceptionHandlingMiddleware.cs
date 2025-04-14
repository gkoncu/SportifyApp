namespace Sportify.WebMVC.Middleware
{
    public class ExceptionHandlingMiddleware(RequestDelegate next)
    {
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"BAAM GÜÜM: {ex.Message}");
                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("Bir hata oluştu. Lütfen tekrar deneyin.");
            }
        }
    }
}
