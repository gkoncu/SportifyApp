using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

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

public sealed class AccountProfileDto
{
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string Email { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? PhotoUrl { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}

public sealed class UpdateAccountProfileRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [Phone]
    public string? PhoneNumber { get; set; }

    [Url]
    public string? PhotoUrl { get; set; }
}
