using System.ComponentModel.DataAnnotations;

namespace Sportify.Api.DTOs.User;

public sealed class UserProfileDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; } = true;
}

public sealed class UserListDto
{
    public int Id { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; }
}

public sealed class UserCreateDto
{
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "User";
}

public sealed class UserUpdateDto
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; } = true;
}

public sealed class UserMiniDto
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = "";
    public int? ClassId { get; set; }
}

public sealed class UserDetailDto
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string? Phone { get; set; }
    public string Address { get; set; } = "";
    public string? Team { get; set; }

    public string StudentName { get; set; } = "";
    public int StudentAge { get; set; }

    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }

    public int? ClassId { get; set; }
}

public sealed class UpdateUserRequest
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [Range(1, 100)]
    public int StudentAge { get; set; }

    public string? Team { get; set; }
    [MaxLength(256)]
    public string? Address { get; set; }

    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    [EmailAddress] public string? FatherEmail { get; set; }

    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    [EmailAddress] public string? MotherEmail { get; set; }
}

public sealed class CreateStudentRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public int StudentAge { get; set; }
    public string? Team { get; set; }
    public string? Address { get; set; }

    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? FatherEmail { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? MotherEmail { get; set; }

    public string? Email { get; set; }
    public string? Phone { get; set; }
}
