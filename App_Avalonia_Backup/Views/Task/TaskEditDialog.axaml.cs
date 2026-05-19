using Avalonia.Controls;

namespace XcmTriple.App.Views.Task;

public partial class TaskEditDialog : Window
{
    public TaskEditDialog()
    {
        InitializeComponent();
    }

    public new void ShowDialog(Window parent)
    {
        Owner = parent;
        ShowDialog(parent);
    }
}