using Avalonia.Controls;
using Avalonia.Interactivity;

namespace XcmTriple.App.Views.Statistics;

public partial class StatisticsView : UserControl
{
    public StatisticsView()
    {
        InitializeComponent();
    }

    private void GroupByChanged(object? sender, SelectionChangedEventArgs e)
    {
        // GroupBy is bound via SelectedIndex; no code-behind needed for basic binding
    }
}