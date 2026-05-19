using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using Xunit;

namespace XcmTriple.Tests;

public class LoginViewModelTests
{
    [Fact]
    public async Task LoginWithCorrectCredentials_ShouldSucceed()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "admin";
        loginVm.Password = "admin123";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.True(loginVm.LoginSucceeded);
        Assert.NotNull(loginVm.CurrentUser);
        Assert.Equal("admin", loginVm.CurrentUser.Username);
        Assert.Equal(UserRole.Admin, loginVm.CurrentUser.Role);
    }

    [Fact]
    public async Task LoginWithWrongPassword_ShouldFail()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "admin";
        loginVm.Password = "wrong";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.False(loginVm.LoginSucceeded);
        Assert.NotEmpty(loginVm.ErrorMessage);
    }

    [Fact]
    public async Task LoginWithEmptyUsername_ShouldShowError()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "";
        loginVm.Password = "admin123";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.NotEmpty(loginVm.ErrorMessage);
        Assert.Contains("用户名", loginVm.ErrorMessage);
    }

    [Fact]
    public async Task LoginWithEmptyPassword_ShouldShowError()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "admin";
        loginVm.Password = "";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.NotEmpty(loginVm.ErrorMessage);
        Assert.Contains("密码", loginVm.ErrorMessage);
    }

    [Fact]
    public async Task LoginAsWorkshopAdmin_ShouldHaveCorrectRole()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "workshop";
        loginVm.Password = "workshop123";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.True(loginVm.LoginSucceeded);
        Assert.Equal(UserRole.WorkshopAdmin, loginVm.CurrentUser!.Role);
    }

    [Fact]
    public async Task LoginAsOperator_ShouldHaveCorrectRole()
    {
        var fakeAuth = new FakeAuthService();
        var loginVm = new LoginViewModelProxy(fakeAuth);

        loginVm.Username = "operator";
        loginVm.Password = "operator123";
        await loginVm.LoginCommand.ExecuteAsync(null);

        Assert.True(loginVm.LoginSucceeded);
        Assert.Equal(UserRole.Operator, loginVm.CurrentUser!.Role);
    }
}

public class LoginViewModelProxy : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
{
    private readonly IAuthService _authService;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public LoginViewModelProxy(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new Command(async () => await LoginAsync());
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool LoginSucceeded { get; private set; }
    public UserDto? CurrentUser { get; private set; }

    public Command LoginCommand { get; }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "请输入用户名";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "请输入密码";
            return;
        }

        var response = await _authService.LoginAsync(new LoginRequest { Username = Username, Password = Password });
        if (response.Success && response.User != null)
        {
            LoginSucceeded = true;
            CurrentUser = response.User;
        }
        else
        {
            ErrorMessage = response.ErrorMessage ?? "登录失败";
        }
    }
}

public class Command : System.Windows.Input.ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public Command(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object? parameter) => _execute();
    public event EventHandler? CanExecuteChanged { add { } remove { } }

    public async Task ExecuteAsync(object? parameter)
    {
        if (CanExecute(parameter))
        {
            var task = _execute.Target as Task;
            if (task != null) await task;
            else _execute();
        }
    }
}
