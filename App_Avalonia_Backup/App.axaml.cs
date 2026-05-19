using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using XcmTriple.App.ViewModels.Shell;
using XcmTriple.App.ViewModels.Auth;
using XcmTriple.App.ViewModels.Product;
using XcmTriple.App.ViewModels.Category;
using XcmTriple.App.ViewModels.Task;
using XcmTriple.App.ViewModels.Detection;
using XcmTriple.App.ViewModels.Statistics;
using XcmTriple.App.ViewModels.Log;
using XcmTriple.App.ViewModels.Settings;
using XcmTriple.App.Views.Shell;
using XcmTriple.App.Views.Auth;
using XcmTriple.Core.Interfaces;
using XcmTriple.Services;
using XcmTriple.Services.DetectionEngine;
using XcmTriple.Infrastructure.Data;

namespace XcmTriple.App;

public partial class App : Application
{
    private static IServiceProvider? _serviceProvider;

    public static IServiceProvider Services => _serviceProvider ?? throw new InvalidOperationException("ServiceProvider not initialized");

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        // Initialize DI container
        var services = ConfigureServices();
        _serviceProvider = services.BuildServiceProvider();
    }

    private static IServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();

        // Services (Phase 2 - factory delegates)
        services.AddSingleton<IAuthService>(sp => new AuthService());
        services.AddSingleton<IProductService>(sp => new ProductService());
        services.AddSingleton<IProductConfigService>(sp => new ProductConfigService());
        services.AddSingleton<ICategoryService>(sp => new CategoryService());
        services.AddSingleton<IDetectionTaskService>(sp => new DetectionTaskService(
            sp.GetRequiredService<IDetectionEngine>(),
            sp.GetRequiredService<ISystemLogService>()));
        services.AddSingleton<IDetectionStatisticsService>(sp => new DetectionStatisticsService());
        services.AddSingleton<ISystemLogService>(sp => new SystemLogService());
        services.AddSingleton<IRecipeService>(sp => new RecipeService());
        services.AddSingleton<Core.Interfaces.IUserService>(sp => new UserService(
            sp.GetRequiredService<XcmTripleDbContext>(),
            Guid.Empty,
            "System"));

        // BackgroundServices
        services.AddSingleton<IDetectionLogService, DetectionLogService>();
        services.AddSingleton<IImageStorageService, ImageStorageService>();

        // DetectionEngine
        services.AddSingleton<IDetectionEngine, V4VisionMasterService>();

        // Infrastructure
        services.AddDbContext<XcmTripleDbContext>();

        // ViewModels (Phase 3 - DI for ViewModels)
        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<SideMenuViewModel>();
        services.AddTransient<ProductListViewModel>();
        services.AddTransient<CategoryTreeViewModel>();
        services.AddTransient<TaskViewModel>();
        services.AddTransient<DetectionMonitorViewModel>();
        services.AddTransient<StatisticsViewModel>();
        services.AddTransient<LogQueryViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<UserManagementViewModel>();

        return services;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginViewModel = Services.GetRequiredService<LoginViewModel>();
            var mainWindowViewModel = Services.GetRequiredService<MainWindowViewModel>();

            LoginView? loginWindow = null;
            loginViewModel.LoginSucceeded += user =>
            {
                mainWindowViewModel.OnLoginSucceeded(user);
                var mainWindow = new MainWindow
                {
                    DataContext = mainWindowViewModel,
                };
                desktop.MainWindow = mainWindow;
                mainWindow.Show();
                loginWindow?.Close();
            };

            loginViewModel.ChangePasswordRequested += user =>
            {
                var dialogVm = new ChangePasswordDialogViewModel(user.Id, Services.GetRequiredService<IAuthService>());
                var dialog = new ChangePasswordDialog(dialogVm);
                if (loginWindow != null)
                    dialog.ShowDialog(loginWindow);
            };

            loginWindow = new LoginView(loginViewModel);
            desktop.MainWindow = loginWindow;
            loginWindow.Show();
            loginWindow.Activate();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
