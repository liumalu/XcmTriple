using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;

namespace XcmTriple.Core.DTOs.User;

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateUserRequest
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RealName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
}

public class UserQueryRequest : PagedRequest
{
    public string? Username { get; set; }
    public string? RealName { get; set; }
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
}