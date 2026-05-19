using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Auth;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    public LoginViewModel() : this(new AuthService())
    {
    }

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new AsyncRelayCommand(LoginAsync);
        ResetCommand = new RelayCommand(Reset);
    }

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoggingIn;

    [ObservableProperty]
    private UserDto? _currentUser;

    public bool IsLoggedIn => CurrentUser != null;

    [ObservableProperty]
    private string _loginButtonBackground = "#07C160";

    public AsyncRelayCommand LoginCommand { get; }

    public RelayCommand ResetCommand { get; }

    public event Action<UserDto>? LoginSucceeded;
    public event Action<UserDto>? ChangePasswordRequested;

    private async System.Threading.Tasks.Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "请输入账号";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "请输入密码";
            return;
        }

        IsLoggingIn = true;
        ErrorMessage = string.Empty;

        try
        {
            var response = await _authService.LoginAsync(new LoginRequest
            {
                Username = Username,
                Password = Password
            });

            if (response.Success && response.User != null)
            {
                CurrentUser = response.User;
                LoginSucceeded?.Invoke(response.User);
            }
            else
            {
                ErrorMessage = response.ErrorMessage ?? "登录失败";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登录异常: {ex.Message}";
        }
        finally
        {
            IsLoggingIn = false;
        }
    }

    private void Reset()
    {
        Username = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    public RelayCommand ChangePasswordCommand => new RelayCommand(
        () => { if (CurrentUser != null) ChangePasswordRequested?.Invoke(CurrentUser); },
        () => CurrentUser != null
    );
}
