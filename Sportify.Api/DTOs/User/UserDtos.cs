namespace Sportify.Api.DTOs.User;

public sealed record UserProfileDto(int Id, string? Username, string? Email, string Role);
public sealed record UserListDto(int Id, string? Username, string? Email, string Role, bool IsActive);
public sealed record UserCreateDto(string Username, string Email, string Password, string Role);
public sealed record UserUpdateDto(int Id, string Username, string Email, string Role, bool IsActive);
