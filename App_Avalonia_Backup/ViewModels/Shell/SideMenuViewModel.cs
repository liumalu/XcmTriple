using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XcmTriple.App.ViewModels.Common;
using XcmTriple.Core.Enums;

namespace XcmTriple.App.ViewModels.Shell;

public partial class SideMenuViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isCollapsed;

    [ObservableProperty]
    private string _collapseText = "◀";

    [ObservableProperty]
    private ObservableCollection<MenuGroupViewModel> _menuGroups = new();

    // Event for navigation requests
    public event Action<string>? NavigationRequested;

    public IRelayCommand ToggleCollapseCommand { get; }
    public IRelayCommand<MenuGroupViewModel> ExpandGroupCommand { get; }
    public IRelayCommand<MenuItemViewModel> NavigateCommand { get; }

    public SideMenuViewModel()
    {
        ToggleCollapseCommand = new RelayCommand(ToggleCollapse);
        ExpandGroupCommand = new RelayCommand<MenuGroupViewModel>(ExpandGroup);
        NavigateCommand = new RelayCommand<MenuItemViewModel>(OnNavigate);
        InitMenuGroups();
    }

    public static SideMenuViewModel CreateDefault() => new SideMenuViewModel();

    private void ToggleCollapse()
    {
        IsCollapsed = !IsCollapsed;
        CollapseText = IsCollapsed ? "▶" : "◀";
    }

    private void OnNavigate(MenuItemViewModel? item)
    {
        if (item == null) return;
        NavigationRequested?.Invoke(item.ViewTypeName);
    }

    private void ExpandGroup(MenuGroupViewModel? group)
    {
        if (group == null) return;
        foreach (var g in MenuGroups)
            if (g != group) g.IsExpanded = false;
        group.IsExpanded = !group.IsExpanded;
    }

    public void UpdateRole(UserRole? role)
    {
        foreach (var group in MenuGroups)
        {
            group.IsVisible = role.HasValue && role.Value <= group.RequiredRole;
            foreach (var item in group.Items)
                item.IsVisible = role.HasValue && role.Value <= item.RequiredRole;
        }
    }

    private void InitMenuGroups()
    {
        MenuGroups = new ObservableCollection<MenuGroupViewModel>
        {
            new MenuGroupViewModel { Name = "产品管理", Icon = "📦", RequiredRole = UserRole.WorkshopAdmin, Items = new ObservableCollection<MenuItemViewModel> {
                new MenuItemViewModel { Name = "产品查询", ViewTypeName = "产品管理", RequiredRole = UserRole.WorkshopAdmin },
                new MenuItemViewModel { Name = "分类管理", ViewTypeName = "分类管理", RequiredRole = UserRole.WorkshopAdmin }
            }},
            new MenuGroupViewModel { Name = "任务管理", Icon = "📋", RequiredRole = UserRole.Operator, Items = new ObservableCollection<MenuItemViewModel> {
                new MenuItemViewModel { Name = "任务查询", ViewTypeName = "任务管理", RequiredRole = UserRole.Operator },
                new MenuItemViewModel { Name = "任务执行", ViewTypeName = "任务执行", RequiredRole = UserRole.Operator }
            }},
            new MenuGroupViewModel { Name = "任务统计", Icon = "📊", RequiredRole = UserRole.Operator, Items = new ObservableCollection<MenuItemViewModel> {
                new MenuItemViewModel { Name = "任务统计", ViewTypeName = "任务统计", RequiredRole = UserRole.Operator }
            }},
            new MenuGroupViewModel { Name = "日志查询", Icon = "📝", RequiredRole = UserRole.Operator, Items = new ObservableCollection<MenuItemViewModel> {
                new MenuItemViewModel { Name = "操作日志", ViewTypeName = "操作日志", RequiredRole = UserRole.Operator },
                new MenuItemViewModel { Name = "检测日志", ViewTypeName = "检测日志", RequiredRole = UserRole.Operator }
            }},
            new MenuGroupViewModel { Name = "系统设置", Icon = "⚙️", RequiredRole = UserRole.Admin, Items = new ObservableCollection<MenuItemViewModel> {
                new MenuItemViewModel { Name = "VisionMaster配置", ViewTypeName = "系统设置", RequiredRole = UserRole.Admin },
                new MenuItemViewModel { Name = "用户管理", ViewTypeName = "用户管理", RequiredRole = UserRole.Admin }
            }}
        };
    }
}

public partial class MenuGroupViewModel : ViewModelBase
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public UserRole RequiredRole { get; set; } = UserRole.Operator;
    public ObservableCollection<MenuItemViewModel> Items { get; set; } = new();

    [ObservableProperty]
    private bool _isExpanded;

    [ObservableProperty]
    private bool _isVisible = true;

    public bool HasSubItems => Items.Count > 1;
}

public partial class MenuItemViewModel : ViewModelBase
{
    public string Name { get; set; } = string.Empty;
    public string ViewTypeName { get; set; } = string.Empty;
    public UserRole RequiredRole { get; set; } = UserRole.Operator;

    [ObservableProperty]
    private bool _isVisible = true;
}