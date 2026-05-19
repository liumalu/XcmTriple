using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Auth;

public partial class ChangePasswordDialogViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly Guid _userId;

    [ObservableProperty]
    private string _oldPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isProcessing;

    public ChangePasswordDialogViewModel() : this(Guid.Empty, new AuthService())
    {
    }

    public ChangePasswordDialogViewModel(Guid userId, IAuthService authService)
    {
        _userId = userId;
        _authService = authService;
    }

    public RelayCommand ConfirmCommand => new RelayCommand(
        async () => await ConfirmAsync(),
        () => !IsProcessing && !string.IsNullOrWhiteSpace(OldPassword) &&
              !string.IsNullOrWhiteSpace(NewPassword) && !string.IsNullOrWhiteSpace(ConfirmPassword)
    );

    public RelayCommand CancelCommand => new RelayCommand(() => Cancelled?.Invoke());

    public event Action<bool>? Closed;
    public event Action? Cancelled;

    private async System.Threading.Tasks.Task ConfirmAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(OldPassword))
        {
            ErrorMessage = "请输入旧密码";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ErrorMessage = "请输入新密码";
            return;
        }

        if (NewPassword.Length < 6)
        {
            ErrorMessage = "新密码长度不能少于6位";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "新密码与确认密码不一致";
            return;
        }

        IsProcessing = true;

        try
        {
            var response = await _authService.ChangePasswordAsync(_userId, OldPassword, NewPassword);
            if (response)
            {
                Closed?.Invoke(true);
            }
            else
            {
                ErrorMessage = "修改密码失败，旧密码可能不正确";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"修改密码异常: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
