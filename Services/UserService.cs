using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using XcmTriple.Core.Entities;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.Services;

// Using fully qualified names for all type references to avoid ambiguity
public class UserService : XcmTriple.Core.Interfaces.IUserService
{
    private readonly XcmTripleDbContext _db;
    private readonly Guid _currentUserId;
    private readonly string _currentUserName;

    public UserService(XcmTripleDbContext db, Guid currentUserId, string currentUserName)
    {
        _db = db;
        _currentUserId = currentUserId;
        _currentUserName = currentUserName;
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> XcmTriple.Core.Interfaces.IUserService.GetByIdAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null || user.DeleteFlag)
            return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Fail("USER_NOT_FOUND", "用户不存在");

        return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Ok(MapToDto(user));
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.Common.PagedResponse<XcmTriple.Core.DTOs.User.UserDto>>> XcmTriple.Core.Interfaces.IUserService.GetAllAsync(XcmTriple.Core.DTOs.User.UserQueryRequest request)
    {
        if (request.PageIndex < 1) request.PageIndex = 1;

        var query = _db.Users.Where(u => !u.DeleteFlag);

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            var escaped = request.Username.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            query = query.Where(u => u.Username.Contains(escaped));
        }

        if (!string.IsNullOrWhiteSpace(request.RealName))
            query = query.Where(u => u.RealName.Contains(request.RealName));

        if (request.Role.HasValue)
            query = query.Where(u => u.Role == request.Role.Value);

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        var totalCount = await query.CountAsync();

        query = request.SortDescending
            ? query.OrderByDescending(u => u.CreatedAt)
            : query.OrderBy(u => u.CreatedAt);

        var skip = (request.PageIndex - 1) * request.PageSize;
        var items = await query.Skip(skip).Take(request.PageSize).ToListAsync();

        var dtos = items.Select(MapToDto).ToList();
        var response = new XcmTriple.Core.DTOs.Common.PagedResponse<XcmTriple.Core.DTOs.User.UserDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        };

        return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.Common.PagedResponse<XcmTriple.Core.DTOs.User.UserDto>>.Ok(response);
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> XcmTriple.Core.Interfaces.IUserService.CreateAsync(XcmTriple.Core.DTOs.User.CreateUserRequest request)
    {
        var exists = await _db.Users.AnyAsync(u => u.Username == request.Username && !u.DeleteFlag);
        if (exists)
            return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Fail("USERNAME_EXISTS", "用户名已存在");

        var user = new User
        {
            Username = request.Username,
            RealName = request.RealName,
            PasswordHash = HashPassword(request.Password),
            Role = request.Role,
            IsActive = request.IsActive,
            CreatedBy = _currentUserId,
            CreatedByName = _currentUserName,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Fail("USERNAME_EXISTS", "用户名已存在");
        }

        return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Ok(MapToDto(user));
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> XcmTriple.Core.Interfaces.IUserService.UpdateAsync(XcmTriple.Core.DTOs.User.UpdateUserRequest request)
    {
        var user = await _db.Users.FindAsync(request.Id);
        if (user == null || user.DeleteFlag)
            return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Fail("USER_NOT_FOUND", "用户不存在");

        var exists = await _db.Users.AnyAsync(u => u.Username == request.Username && u.Id != request.Id && !u.DeleteFlag);
        if (exists)
            return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Fail("USERNAME_EXISTS", "用户名已存在");

        user.RealName = request.RealName;
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        user.UpdatedBy = _currentUserId;
        user.UpdatedByName = _currentUserName;
        user.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.Password))
            user.PasswordHash = HashPassword(request.Password);

        await _db.SaveChangesAsync();

        return XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>.Ok(MapToDto(user));
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse> XcmTriple.Core.Interfaces.IUserService.DeleteAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null || user.DeleteFlag)
            return XcmTriple.Core.DTOs.Common.ApiResponse.Fail("USER_NOT_FOUND", "用户不存在");

        user.DeleteFlag = true;
        user.UpdatedBy = _currentUserId;
        user.UpdatedByName = _currentUserName;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return XcmTriple.Core.DTOs.Common.ApiResponse.Ok();
    }

    async System.Threading.Tasks.Task<XcmTriple.Core.DTOs.Common.ApiResponse> XcmTriple.Core.Interfaces.IUserService.SetStatusAsync(Guid id, bool isActive)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null || user.DeleteFlag)
            return XcmTriple.Core.DTOs.Common.ApiResponse.Fail("USER_NOT_FOUND", "用户不存在");

        user.IsActive = isActive;
        user.UpdatedBy = _currentUserId;
        user.UpdatedByName = _currentUserName;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return XcmTriple.Core.DTOs.Common.ApiResponse.Ok();
    }

    private static string HashPassword(string password)
    {
        var salt = "XcmTripleSalt2024";
        var combined = salt + password;
        var bytes = Encoding.UTF8.GetBytes(combined);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    private static XcmTriple.Core.DTOs.User.UserDto MapToDto(User user)
    {
        return new XcmTriple.Core.DTOs.User.UserDto
        {
            Id = user.Id,
            Username = user.Username,
            RealName = user.RealName,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            CreatedByName = user.CreatedByName
        };
    }
}