using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.App.Views.Settings;
using XcmTriple.Core.DTOs.Common;
using XcmTriple.Core.DTOs.User;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;

namespace XcmTriple.App.ViewModels.Settings;

public partial class UserManagementViewModel : ViewModelBase
{
    private readonly IUserService _userService;
    private Guid _currentUserId;

    public UserManagementViewModel() : this(new UserService(null, Guid.Empty, "System"))
    {
    }

    public UserManagementViewModel(IUserService? userService)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));

        // Get current user ID from auth service
        if (_authService == null)
            _authService = new AuthService();
        var currentUser = _authService.GetCurrentUserAsync().GetAwaiter().GetResult();
        if (currentUser != null)
            _currentUserId = currentUser.Id;

        RefreshCommand = new RelayCommand(async () => await LoadUsersAsync());
        SearchCommand = new RelayCommand(async () => await LoadUsersAsync());
        ResetCommand = new RelayCommand(ResetQuery);
        AddCommand = new RelayCommand(() => ShowAddDialog());
        EditCommand = new RelayCommand(() => ShowEditDialog(), () => SelectedUser != null);
        DeleteCommand = new RelayCommand(async () => await DeleteUserAsync(), () => SelectedUser != null);
        ToggleStatusCommand = new RelayCommand(async () => await ToggleStatusAsync(), () => SelectedUser != null);

        PageSizeOptions = new ObservableCollection<int> { 10, 20, 50, 100 };

        _ = LoadUsersAsync();
    }

    private static IAuthService? _authService;

    // Query conditions
    [ObservableProperty]
    private string _queryUsername = string.Empty;

    [ObservableProperty]
    private UserRole? _queryRole;

    [ObservableProperty]
    private bool? _queryIsActive;

    [ObservableProperty]
    private bool _isQueryExpanded = true;

    // List data
    [ObservableProperty]
    private ObservableCollection<UserItemViewModel> _users = new();

    [ObservableProperty]
    private UserItemViewModel? _selectedUser;

    [ObservableProperty]
    private bool _isLoading;

    // Pagination
    [ObservableProperty]
    private int _pageIndex = 1;

    [ObservableProperty]
    private int _pageSize = 10;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private int _totalPages;

    public ObservableCollection<int> PageSizeOptions { get; }

    // Role options for filter dropdown
    public ObservableCollection<RoleItem> RoleOptions { get; } = new()
    {
        new RoleItem { Role = null, Display = "全部" },
        new RoleItem { Role = UserRole.Admin, Display = "管理员" },
        new RoleItem { Role = UserRole.WorkshopAdmin, Display = "车间管理员" },
        new RoleItem { Role = UserRole.Operator, Display = "操作员" }
    };

    // Status options for filter dropdown
    public ObservableCollection<StatusItem> StatusOptions { get; } = new()
    {
        new StatusItem { Status = null, Display = "全部" },
        new StatusItem { Status = true, Display = "启用" },
        new StatusItem { Status = false, Display = "禁用" }
    };

    public RelayCommand RefreshCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand ToggleStatusCommand { get; }

    // Selected index for query ComboBoxes (0=全部, 1,2,3 for specific values)
    [ObservableProperty]
    private int _queryRoleSelectedIndex;

    [ObservableProperty]
    private int _queryStatusSelectedIndex;

    partial void OnQueryRoleSelectedIndexChanged(int value)
    {
        QueryRole = value switch
        {
            1 => UserRole.Admin,
            2 => UserRole.WorkshopAdmin,
            3 => UserRole.Operator,
            _ => (UserRole?)null
        };
    }

    partial void OnQueryStatusSelectedIndexChanged(int value)
    {
        QueryIsActive = value switch
        {
            1 => true,
            2 => false,
            _ => (bool?)null
        };
    }

    // Edit dialog ViewModel
    [ObservableProperty]
    private UserEditViewModel? _editViewModel;

    private async System.Threading.Tasks.Task LoadUsersAsync()
    {
        IsLoading = true;
        try
        {
            var request = new UserQueryRequest
            {
                Username = QueryUsername,
                Role = QueryRole,
                IsActive = QueryIsActive,
                PageIndex = PageIndex,
                PageSize = PageSize
            };

            var response = await _userService.GetAllAsync(request);
            if (response.Success && response.Data != null)
            {
                Users = new ObservableCollection<UserItemViewModel>(
                    response.Data.Items.Select(u => new UserItemViewModel
                    {
                        Id = u.Id,
                        Username = u.Username,
                        RealName = u.RealName,
                        Role = u.Role,
                        RoleDisplay = GetRoleDisplay(u.Role),
                        IsActive = u.IsActive,
                        CreatedAt = u.CreatedAt
                    })
                );

                TotalCount = response.Data.TotalCount;
                TotalPages = (int)Math.Ceiling((double)response.Data.TotalCount / response.Data.PageSize);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ResetQuery()
    {
        QueryUsername = string.Empty;
        QueryRoleSelectedIndex = 0;
        QueryStatusSelectedIndex = 0;
        QueryRole = null;
        QueryIsActive = null;
        PageIndex = 1;
    }

    private async void ShowAddDialog()
    {
        var dialogVm = new UserEditViewModel
        {
            IsEditing = false,
            Username = string.Empty,
            RealName = string.Empty,
            Password = string.Empty,
            Role = UserRole.Operator,
            RoleSelectedIndex = 3, // Operator
            IsActive = true
        };

        var dialog = new UserEditDialog { DataContext = dialogVm };
        var desktop = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var parentWindow = desktop?.MainWindow;
        var result = await dialog.ShowDialog<bool>(parentWindow);
        if (!result) return;

        // Save new user
        var request = new XcmTriple.Core.DTOs.User.CreateUserRequest
        {
            Username = dialogVm.Username,
            RealName = dialogVm.RealName,
            Password = dialogVm.Password,
            Role = dialogVm.Role,
            IsActive = dialogVm.IsActive
        };

        await _userService.CreateAsync(request);
        await LoadUsersAsync();
    }

    private async void ShowEditDialog()
    {
        if (SelectedUser == null) return;

        var roleIndex = SelectedUser.Role switch
        {
            UserRole.Admin => 1,
            UserRole.WorkshopAdmin => 2,
            UserRole.Operator => 3,
            _ => 0
        };

        var dialogVm = new UserEditViewModel
        {
            IsEditing = true,
            UserId = SelectedUser.Id,
            Username = SelectedUser.Username,
            RealName = SelectedUser.RealName,
            Password = string.Empty,
            Role = SelectedUser.Role,
            RoleSelectedIndex = roleIndex,
            IsActive = SelectedUser.IsActive
        };

        var dialog = new UserEditDialog { DataContext = dialogVm };
        var desktop = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var parentWindow = desktop?.MainWindow;
        var result = await dialog.ShowDialog<bool>(parentWindow);
        if (!result) return;

        // Save edited user
        var request = new XcmTriple.Core.DTOs.User.UpdateUserRequest
        {
            Id = dialogVm.UserId,
            Username = dialogVm.Username,
            RealName = dialogVm.RealName,
            Password = string.IsNullOrEmpty(dialogVm.Password) ? null : dialogVm.Password,
            Role = dialogVm.Role,
            IsActive = dialogVm.IsActive
        };

        await _userService.UpdateAsync(request);
        await LoadUsersAsync();
    }

    private async System.Threading.Tasks.Task DeleteUserAsync()
    {
        if (SelectedUser == null) return;

        // Prevent deleting self
        if (SelectedUser.Id == _currentUserId) return;

        await _userService.DeleteAsync(SelectedUser.Id);
        await LoadUsersAsync();
    }

    private async System.Threading.Tasks.Task ToggleStatusAsync()
    {
        if (SelectedUser == null) return;

        await _userService.SetStatusAsync(SelectedUser.Id, !SelectedUser.IsActive);
        await LoadUsersAsync();
    }

    partial void OnPageIndexChanged(int value)
    {
        _ = LoadUsersAsync();
    }

    partial void OnPageSizeChanged(int value)
    {
        PageIndex = 1;
        _ = LoadUsersAsync();
    }

    private static string GetRoleDisplay(UserRole role) => role switch
    {
        UserRole.Admin => "管理员",
        UserRole.WorkshopAdmin => "车间管理员",
        UserRole.Operator => "操作员",
        _ => "未知"
    };
}

public partial class UserItemViewModel : ViewModelBase
{
    public Guid Id { get; set; }

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _realName = string.Empty;

    [ObservableProperty]
    private UserRole _role;

    public string RoleDisplay { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isActive;

    public DateTime CreatedAt { get; set; }

    public string CreatedAtDisplay => CreatedAt.ToString("yyyy-MM-dd HH:mm");
}

public class RoleItem
{
    public UserRole? Role { get; set; }
    public string Display { get; set; } = string.Empty;
}

public class StatusItem
{
    public bool? Status { get; set; }
    public string Display { get; set; } = string.Empty;
}

public partial class UserEditViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private Guid _userId;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _realName = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private UserRole _role;

    [ObservableProperty]
    private int _roleSelectedIndex;

    [ObservableProperty]
    private bool _isActive = true;

    partial void OnRoleSelectedIndexChanged(int value)
    {
        Role = value switch
        {
            1 => UserRole.Admin,
            2 => UserRole.WorkshopAdmin,
            3 => UserRole.Operator,
            _ => UserRole.Operator
        };
    }
}