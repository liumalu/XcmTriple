using Avalonia.Controls;
using Avalonia.Interactivity;
using XcmTriple.App.ViewModels.Settings;

namespace XcmTriple.App.Views.Settings;

public partial class UserEditDialog : Window
{
    public bool DialogResult { get; private set; }

    public UserEditDialog()
    {
        InitializeComponent();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }
}