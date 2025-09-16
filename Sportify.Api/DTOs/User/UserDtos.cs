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
