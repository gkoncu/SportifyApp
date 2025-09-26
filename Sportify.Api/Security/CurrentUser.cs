using Sportify.Shared.Constants;
using System.Security.Claims;

public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsAdmin { get; }
    bool IsCoach { get; }
}

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public CurrentUser(IHttpContextAccessor http) => _http = http;

    public Guid? UserId
    {
        get
        {
            var id = _http.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out var g) ? g : null;
        }
    }

    public bool IsAdmin => _http.HttpContext?.User?.IsInRole(RoleNames.Admin) == true;
    public bool IsCoach => _http.HttpContext?.User?.IsInRole(RoleNames.Coach) == true;
}
