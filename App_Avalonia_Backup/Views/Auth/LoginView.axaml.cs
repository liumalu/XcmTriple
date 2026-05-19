using Avalonia.Controls;
using XcmTriple.App.ViewModels.Auth;

namespace XcmTriple.App.Views.Auth;

public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
    }

    public LoginView(LoginViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}
