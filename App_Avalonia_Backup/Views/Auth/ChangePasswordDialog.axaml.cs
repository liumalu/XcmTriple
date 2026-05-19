using Avalonia.Controls;
using XcmTriple.App.ViewModels.Auth;

namespace XcmTriple.App.Views.Auth;

public partial class ChangePasswordDialog : Window
{
    public ChangePasswordDialog()
    {
        InitializeComponent();
    }

    public ChangePasswordDialog(ChangePasswordDialogViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.Closed += result => Close(result);
    }
}
