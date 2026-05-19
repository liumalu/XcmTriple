using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.App.ViewModels.Product;
using XcmTriple.App.ViewModels.Category;
using XcmTriple.App.ViewModels.Task;
using XcmTriple.App.ViewModels.Detection;
using XcmTriple.App.ViewModels.Statistics;
using XcmTriple.App.ViewModels.Log;
using XcmTriple.App.ViewModels.Settings;
using XcmTriple.Core.DTOs.User;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;
using UserDto = XcmTriple.Core.Interfaces.UserDto;

namespace XcmTriple.App.ViewModels.Shell;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly IServiceProvider _serviceProvider;
    private object? _currentView;
    private string _statusText = "就绪";
    private UserDto? _currentUser;
    private bool _isLoggedIn;
    private SideMenuViewModel _sideMenu;

    public SideMenuViewModel SideMenu => _sideMenu;

    public MainWindowViewModel() : this(null, null) { }

    public MainWindowViewModel(IAuthService? authService, IServiceProvider? serviceProvider)
    {
        _authService = authService ?? new AuthService();
        _serviceProvider = serviceProvider ?? App.Services;

        NavigateCommand = new RelayCommand<string>(Navigate);
        LogoutCommand = new RelayCommand(Logout);

        _sideMenu = _serviceProvider.GetRequiredService<SideMenuViewModel>();
        _sideMenu.NavigationRequested += Navigate;

        MenuItems = new ObservableCollection<LegacyMenuItemViewModel>
        {
            new LegacyMenuItemViewModel { Name = "产品查询", ViewTypeName = "产品管理", RequiredRole = UserRole.WorkshopAdmin },
            new LegacyMenuItemViewModel { Name = "分类管理", ViewTypeName = "分类管理", RequiredRole = UserRole.WorkshopAdmin },
            new LegacyMenuItemViewModel { Name = "任务查询", ViewTypeName = "任务管理", RequiredRole = UserRole.Operator },
            new LegacyMenuItemViewModel { Name = "任务执行", ViewTypeName = "任务执行", RequiredRole = UserRole.Operator },
            new LegacyMenuItemViewModel { Name = "任务统计", ViewTypeName = "任务统计", RequiredRole = UserRole.Operator },
            new LegacyMenuItemViewModel { Name = "操作日志", ViewTypeName = "操作日志", RequiredRole = UserRole.Operator },
            new LegacyMenuItemViewModel { Name = "检测日志", ViewTypeName = "检测日志", RequiredRole = UserRole.Operator },
            new LegacyMenuItemViewModel { Name = "系统设置", ViewTypeName = "系统设置", RequiredRole = UserRole.Admin },
            new LegacyMenuItemViewModel { Name = "用户管理", ViewTypeName = "用户管理", RequiredRole = UserRole.Admin }
        };

        Pages = new ObservableCollection<NavItem>
        {
            new NavItem { Name = "产品管理", ViewType = typeof(Product.ProductListViewModel) },
            new NavItem { Name = "分类管理", ViewType = typeof(Category.CategoryTreeViewModel) },
            new NavItem { Name = "任务管理", ViewType = typeof(Task.TaskViewModel) },
            new NavItem { Name = "任务执行", ViewType = typeof(Detection.DetectionMonitorViewModel) },
            new NavItem { Name = "任务统计", ViewType = typeof(Statistics.StatisticsViewModel) },
            new NavItem { Name = "操作日志", ViewType = typeof(Log.LogQueryViewModel) },
            new NavItem { Name = "检测日志", ViewType = typeof(Log.LogQueryViewModel) },
            new NavItem { Name = "系统设置", ViewType = typeof(Settings.SettingsViewModel) },
            new NavItem { Name = "用户管理", ViewType = typeof(Settings.UserManagementViewModel) }
        };
    }

    public ObservableCollection<LegacyMenuItemViewModel> MenuItems { get; }
    public ObservableCollection<NavItem> Pages { get; }

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        set
        {
            if (SetProperty(ref _isLoggedIn, value))
            {
                UpdateMenuVisibility();
            }
        }
    }

    public UserDto? CurrentUser
    {
        get => _currentUser;
        set
        {
            if (SetProperty(ref _currentUser, value))
            {
                IsLoggedIn = value != null;
                UpdateMenuVisibility();
                OnPropertyChanged(nameof(CurrentUserDisplay));
            }
        }
    }

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public string CurrentUserDisplay => CurrentUser != null
        ? $"当前用户: {CurrentUser.Username} ({CurrentUser.Role})"
        : "未登录";

    public RelayCommand<string> NavigateCommand { get; }
    public RelayCommand LogoutCommand { get; }

    public void OnLoginSucceeded(UserDto user)
    {
        CurrentUser = user;
        var dashboardVm = _serviceProvider.GetRequiredService<DashboardViewModel>();
        dashboardVm.NavigationRequested += Navigate;
        CurrentView = dashboardVm;
        StatusText = "当前: 首页";
        SideMenu.NavigationRequested += Navigate;
        SideMenu.UpdateRole(user.Role);
    }

    private void Navigate(string? viewTypeName)
    {
        if (string.IsNullOrEmpty(viewTypeName)) return;

        var menuItem = MenuItems.FirstOrDefault(m => m.ViewTypeName == viewTypeName);
        if (menuItem != null && !menuItem.IsVisible)
        {
            StatusText = "无权限访问该功能";
            return;
        }

        var navItem = Pages.FirstOrDefault(p => p.Name == viewTypeName);
        if (navItem == null) return;

        CurrentView = _serviceProvider.GetService(navItem.ViewType) ?? CurrentView;

        StatusText = $"当前: {navItem.Name}";
    }

    private async void Logout()
    {
        if (CurrentUser != null)
        {
            await _authService.LogoutAsync(CurrentUser.Id);
        }
        CurrentUser = null;
        CurrentView = null;
        StatusText = "已退出登录";
    }

    private void UpdateMenuVisibility()
    {
        foreach (var item in MenuItems)
        {
            item.UpdateVisibility(CurrentUser?.Role);
        }
    }
}

public class NavItem
{
    public string Name { get; set; } = string.Empty;
    public Type ViewType { get; set; } = typeof(ViewModelBase);
}

public partial class LegacyMenuItemViewModel : ViewModelBase
{
    public string Name { get; set; } = string.Empty;
    public string ViewTypeName { get; set; } = string.Empty;
    public UserRole RequiredRole { get; set; } = UserRole.Operator;

    [ObservableProperty]
    private bool _isVisible;

    public void UpdateVisibility(UserRole? currentRole)
    {
        if (currentRole == null)
        {
            IsVisible = false;
            return;
        }

        IsVisible = currentRole.Value <= RequiredRole;
    }
}