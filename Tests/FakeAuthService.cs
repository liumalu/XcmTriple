using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;

namespace XcmTriple.Tests;

public class FakeAuthService : IAuthService
{
    private readonly Dictionary<string, (string Password, UserDto User)> _users = new();
    private UserDto? _currentUser;

    public FakeAuthService()
    {
        var admin = new UserDto { Id = Guid.NewGuid(), Username = "admin", Role = UserRole.Admin, IsActive = true };
        var workshop = new UserDto { Id = Guid.NewGuid(), Username = "workshop", Role = UserRole.WorkshopAdmin, IsActive = true };
        var op = new UserDto { Id = Guid.NewGuid(), Username = "operator", Role = UserRole.Operator, IsActive = true };

        _users["admin"] = ("admin123", admin);
        _users["workshop"] = ("workshop123", workshop);
        _users["operator"] = ("operator123", op);
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        if (_users.TryGetValue(request.Username, out var entry))
        {
            if (entry.Password == request.Password)
            {
                _currentUser = entry.User;
                return Task.FromResult(new LoginResponse { Success = true, User = entry.User });
            }
        }
        return Task.FromResult(new LoginResponse { Success = false, ErrorMessage = "用户名或密码错误" });
    }

    public Task LogoutAsync(Guid userId)
    {
        _currentUser = null;
        return Task.CompletedTask;
    }

    public Task<UserDto?> GetCurrentUserAsync() => Task.FromResult(_currentUser);

    public Task<bool> ValidatePermissionAsync(Guid userId, UserRole requiredRole)
    {
        if (_currentUser == null || _currentUser.Id != userId) return Task.FromResult(false);
        return Task.FromResult(_currentUser.Role >= requiredRole);
    }

    public Task<UserDto> CreateUserAsync(CreateUserRequest request)
    {
        var user = new UserDto { Id = Guid.NewGuid(), Username = request.Username, Role = request.Role, IsActive = true };
        _users[request.Username] = (request.Password, user);
        return Task.FromResult(user);
    }

    public Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteUserAsync(Guid id) => Task.FromResult(true);

    public Task<bool> ChangePasswordAsync(Guid userId, string oldPassword, string newPassword)
    {
        if (_currentUser == null || _currentUser.Id != userId)
            return Task.FromResult(false);

        if (!_users.TryGetValue(_currentUser.Username, out var entry))
            return Task.FromResult(false);

        if (entry.Password != oldPassword)
            return Task.FromResult(false);

        _users[_currentUser.Username] = (newPassword, entry.User);
        return Task.FromResult(true);
    }

    public Task<PagedResponse<UserDto>> GetAllUsersAsync(PagedRequest request)
    {
        var items = _users.Values.Select(v => v.User).ToList();
        return Task.FromResult(new PagedResponse<UserDto>
        {
            Items = items,
            TotalCount = items.Count,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        });
    }
}
