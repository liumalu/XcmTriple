using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.Enums;
using XcmTriple.Core.Interfaces;
using UserDto = XcmTriple.Core.Interfaces.UserDto;

namespace XcmTriple.App.ViewModels.Shell;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly UserDto? _currentUser;

    public DashboardViewModel() : this(null) { }

    public DashboardViewModel(UserDto? currentUser)
    {
        _currentUser = currentUser;
        InitQuickActions();
    }

    // Event for navigation requests
    public event Action<string>? NavigationRequested;

    public IRelayCommand<QuickActionViewModel> QuickActionCommand { get; private set; }

    public string WelcomeMessage => _currentUser != null
        ? $"欢迎回来，{_currentUser.Username}（{GetRoleDisplay(_currentUser.Role)}）"
        : "欢迎回来";

    public ObservableCollection<QuickActionViewModel> QuickActions { get; } = new();

    private void InitQuickActions()
    {
        QuickActionCommand = new RelayCommand<QuickActionViewModel>(OnQuickAction);

        var allActions = new[]
        {
            new QuickActionViewModel { Icon = "📦", Name = "产品管理", ViewTypeName = "产品管理", RequiredRole = UserRole.WorkshopAdmin },
            new QuickActionViewModel { Icon = "📋", Name = "任务查询", ViewTypeName = "任务管理", RequiredRole = UserRole.Operator },
            new QuickActionViewModel { Icon = "📋", Name = "任务执行", ViewTypeName = "任务执行", RequiredRole = UserRole.Operator },
            new QuickActionViewModel { Icon = "📊", Name = "任务统计", ViewTypeName = "任务统计", RequiredRole = UserRole.Operator },
            new QuickActionViewModel { Icon = "📝", Name = "操作日志", ViewTypeName = "操作日志", RequiredRole = UserRole.Operator },
            new QuickActionViewModel { Icon = "⚙️", Name = "系统设置", ViewTypeName = "系统设置", RequiredRole = UserRole.Operator },
            new QuickActionViewModel { Icon = "👥", Name = "用户管理", ViewTypeName = "用户管理", RequiredRole = UserRole.Admin }
        };

        foreach (var action in allActions)
        {
            // Fixed: use _currentUser?.Role ?? UserRole.Operator
            if ((_currentUser?.Role ?? UserRole.Operator) <= action.RequiredRole)
                QuickActions.Add(action);
        }
    }

    private void OnQuickAction(QuickActionViewModel? action)
    {
        if (action == null) return;
        NavigationRequested?.Invoke(action.ViewTypeName);
    }

    private static string GetRoleDisplay(UserRole role) => role switch
    {
        UserRole.Admin => "管理员",
        UserRole.WorkshopAdmin => "车间管理员",
        UserRole.Operator => "操作员",
        _ => "未知"
    };
}

public class QuickActionViewModel
{
    public string Icon { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ViewTypeName { get; set; } = string.Empty;
    public UserRole RequiredRole { get; set; } = UserRole.Operator;
}