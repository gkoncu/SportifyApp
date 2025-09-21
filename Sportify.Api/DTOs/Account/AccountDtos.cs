namespace Sportify.Api.DTOs.Account;

public sealed class AccountListItemDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? PhotoUrl { get; set; }
}

public sealed class AccountDetailDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? PhotoUrl { get; set; }
}
