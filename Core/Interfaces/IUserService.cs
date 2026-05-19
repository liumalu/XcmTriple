namespace XcmTriple.Core.Interfaces;

// Using fully qualified names to avoid ambiguity with IAuthService.UserDto etc.
public interface IUserService
{
    Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> GetByIdAsync(Guid id);
    Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.Common.PagedResponse<XcmTriple.Core.DTOs.User.UserDto>>> GetAllAsync(XcmTriple.Core.DTOs.User.UserQueryRequest request);
    Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> CreateAsync(XcmTriple.Core.DTOs.User.CreateUserRequest request);
    Task<XcmTriple.Core.DTOs.Common.ApiResponse<XcmTriple.Core.DTOs.User.UserDto>> UpdateAsync(XcmTriple.Core.DTOs.User.UpdateUserRequest request);
    Task<XcmTriple.Core.DTOs.Common.ApiResponse> DeleteAsync(Guid id);
    Task<XcmTriple.Core.DTOs.Common.ApiResponse> SetStatusAsync(Guid id, bool isActive);
}