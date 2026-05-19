using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;

namespace XcmTriple.Core.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task LogoutAsync(Guid userId);
    Task<UserDto?> GetCurrentUserAsync();
    Task<bool> ValidatePermissionAsync(Guid userId, UserRole requiredRole);
    Task<UserDto> CreateUserAsync(CreateUserRequest request);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(Guid id);
    Task<PagedResponse<UserDto>> GetAllUsersAsync(PagedRequest request);
    Task<bool> ChangePasswordAsync(Guid userId, string oldPassword, string newPassword);
}

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Success { get; set; }
    public UserDto? User { get; set; }
    public string? ErrorMessage { get; set; }
}

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Operator;
}

public class UpdateUserRequest
{
    public string? Password { get; set; }
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
}