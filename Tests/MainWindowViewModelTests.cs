using XcmTriple.App.ViewModels.Shell;
using XcmTriple.Core.Enums;
using Xunit;

namespace XcmTriple.Tests;

public class MainWindowViewModelTests
{
    // 菜单项索引对应:
    // [0] 产品查询 - 产品管理 - WorkshopAdmin (1)
    // [1] 分类管理 - 分类管理 - WorkshopAdmin (1)
    // [2] 任务查询 - 任务管理 - Operator (2)
    // [3] 任务执行 - 任务执行 - Operator (2)
    // [4] 任务统计 - 任务统计 - Operator (2)
    // [5] 操作日志 - 操作日志 - Operator (2)
    // [6] 检测日志 - 检测日志 - Operator (2)
    // [7] 系统设置 - 系统设置 - Operator (2)
    // [8] 用户管理 - 用户管理 - Admin (0)

    [Fact]
    public void AdminUser_ShouldSeeAllMenus()
    {
        var vm = new MainWindowViewModel();
        var admin = new Core.Interfaces.UserDto { Id = Guid.NewGuid(), Username = "admin", Role = UserRole.Admin };

        vm.OnLoginSucceeded(admin);

        Assert.True(vm.MenuItems[0].IsVisible); // 产品查询
        Assert.True(vm.MenuItems[1].IsVisible); // 分类管理
        Assert.True(vm.MenuItems[2].IsVisible); // 任务查询
        Assert.True(vm.MenuItems[3].IsVisible); // 任务执行
        Assert.True(vm.MenuItems[4].IsVisible); // 任务统计
        Assert.True(vm.MenuItems[5].IsVisible); // 操作日志
        Assert.True(vm.MenuItems[6].IsVisible); // 检测日志
        Assert.True(vm.MenuItems[7].IsVisible); // 系统设置
        Assert.True(vm.MenuItems[8].IsVisible); // 用户管理
    }

    [Fact]
    public void WorkshopAdmin_ShouldNotSeeSettings()
    {
        var vm = new MainWindowViewModel();
        var workshop = new Core.Interfaces.UserDto { Id = Guid.NewGuid(), Username = "workshop", Role = UserRole.WorkshopAdmin };

        vm.OnLoginSucceeded(workshop);

        Assert.True(vm.MenuItems[0].IsVisible);  // 产品查询 - 可见
        Assert.True(vm.MenuItems[1].IsVisible);  // 分类管理 - 可见
        Assert.True(vm.MenuItems[2].IsVisible);  // 任务查询 - 可见
        Assert.True(vm.MenuItems[3].IsVisible);  // 任务执行 - 可见
        Assert.True(vm.MenuItems[4].IsVisible);  // 任务统计 - 可见
        Assert.True(vm.MenuItems[5].IsVisible);  // 操作日志 - 可见
        Assert.True(vm.MenuItems[6].IsVisible);  // 检测日志 - 可见
        Assert.False(vm.MenuItems[7].IsVisible); // 系统设置 - 不可见 (Operator级别)
        Assert.False(vm.MenuItems[8].IsVisible); // 用户管理 - 不可见 (Admin专属)
    }

    [Fact]
    public void Operator_ShouldNotSeeProductManagementOrSettings()
    {
        var vm = new MainWindowViewModel();
        var op = new Core.Interfaces.UserDto { Id = Guid.NewGuid(), Username = "operator", Role = UserRole.Operator };

        vm.OnLoginSucceeded(op);

        Assert.False(vm.MenuItems[0].IsVisible); // 产品查询 - 不可见
        Assert.False(vm.MenuItems[1].IsVisible); // 分类管理 - 不可见
        Assert.True(vm.MenuItems[2].IsVisible);  // 任务查询 - 可见
        Assert.True(vm.MenuItems[3].IsVisible);  // 任务执行 - 可见
        Assert.True(vm.MenuItems[4].IsVisible);  // 任务统计 - 可见
        Assert.True(vm.MenuItems[5].IsVisible);  // 操作日志 - 可见
        Assert.True(vm.MenuItems[6].IsVisible);  // 检测日志 - 可见
        Assert.False(vm.MenuItems[7].IsVisible); // 系统设置 - 不可见
        Assert.False(vm.MenuItems[8].IsVisible); // 用户管理 - 不可见
    }

    [Fact]
    public void NavigateToInvisibleMenu_ShouldShowNoPermissionMessage()
    {
        var vm = new MainWindowViewModel();
        var op = new Core.Interfaces.UserDto { Id = Guid.NewGuid(), Username = "operator", Role = UserRole.Operator };
        vm.OnLoginSucceeded(op);

        // Operator cannot access 系统设置
        vm.NavigateCommand.Execute("系统设置");

        Assert.Contains("无权限", vm.StatusText);
    }

    [Fact]
    public void NavigateToVisibleMenu_ShouldSwitchView()
    {
        var vm = new MainWindowViewModel();
        var admin = new Core.Interfaces.UserDto { Id = Guid.NewGuid(), Username = "admin", Role = UserRole.Admin };
        vm.OnLoginSucceeded(admin);

        vm.NavigateCommand.Execute("产品管理");

        Assert.Equal("当前: 产品管理", vm.StatusText);
    }
}