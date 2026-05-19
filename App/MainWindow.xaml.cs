using System.Windows;
using System.Windows.Threading;
using XcmTriple.App.Views.Detection;

namespace XcmTriple.App;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (s, e) => CurrentTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _timer.Start();

        MenuDetection_Click(null!, null!);
    }

    private void MenuDashboard_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Dashboard
    }

    private void MenuTask_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Task Management
    }

    private void MenuProduct_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Product Config
    }

    private void MenuDetection_Click(object sender, RoutedEventArgs e)
    {
        ContentArea.Content = new DetectionMonitorView();
    }

    private void MenuLog_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Log Query
    }

    private void MenuStatistics_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Statistics
    }

    private void MenuSettings_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Navigate to Settings
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}