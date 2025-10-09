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

public sealed class UpdateStudentRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? StudentAge { get; set; }

    public string? Team { get; set; }
    public string? Address { get; set; }

    public string? Email { get; set; }
    public string? Phone { get; set; }

    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }
}
