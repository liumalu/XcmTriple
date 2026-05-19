using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Entities;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

public class AuthService : IAuthService
{
    private static UserDto? _currentUser;
    private static readonly object _lock = new();

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);
        if (user == null)
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "用户名或密码错误"
            };
        }

        if (!VerifyPassword(request.Password, user.PasswordHash))
        {
            return new LoginResponse
            {
                Success = false,
                ErrorMessage = "用户名或密码错误"
            };
        }

        lock (_lock)
        {
            _currentUser = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }

        // Log login
        try
        {
            var systemLogService = new SystemLogService();
            await systemLogService.LogAsync(user.Id, "Login", $"用户 {user.Username} 登录成功");
        }
        catch
        {
            // Log failure should not block login
        }

        return new LoginResponse
        {
            Success = true,
            User = _currentUser
        };
    }

    public Task LogoutAsync(Guid userId)
    {
        lock (_lock)
        {
            _currentUser = null;
        }
        return Task.CompletedTask;
    }

    public Task<UserDto?> GetCurrentUserAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_currentUser);
        }
    }

    public Task<bool> ValidatePermissionAsync(Guid userId, UserRole requiredRole)
    {
        lock (_lock)
        {
            if (_currentUser == null || _currentUser.Id != userId)
                return Task.FromResult(false);

            return Task.FromResult(_currentUser.Role >= requiredRole);
        }
    }

    public async Task<UserDto> CreateUserAsync(CreateUserRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var exists = await db.Users.AnyAsync(u => u.Username == request.Username);
        if (exists)
        {
            throw new InvalidOperationException($"用户名 {request.Username} 已存在");
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = HashPassword(request.Password),
            Role = request.Role,
            IsActive = true
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var user = await db.Users.FindAsync(id);
        if (user == null)
        {
            throw new KeyNotFoundException($"用户 {id} 不存在");
        }

        if (!string.IsNullOrEmpty(request.Password))
        {
            user.PasswordHash = HashPassword(request.Password);
        }

        if (request.Role.HasValue)
        {
            user.Role = request.Role.Value;
        }

        if (request.IsActive.HasValue)
        {
            user.IsActive = request.IsActive.Value;
        }

        await db.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        await using var db = new XcmTripleDbContext();

        var user = await db.Users.FindAsync(id);
        if (user == null)
        {
            return false;
        }

        user.IsActive = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<PagedResponse<UserDto>> GetAllUsersAsync(PagedRequest request)
    {
        await using var db = new XcmTripleDbContext();

        var query = db.Users.AsQueryable();
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return new PagedResponse<UserDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string oldPassword, string newPassword)
    {
        await using var db = new XcmTripleDbContext();

        var user = await db.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        if (!VerifyPassword(oldPassword, user.PasswordHash))
        {
            return false;
        }

        user.PasswordHash = HashPassword(newPassword);
        await db.SaveChangesAsync();

        return true;
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }
}