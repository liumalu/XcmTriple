using System.Windows.Controls;
using OCRDemoCs;

namespace XcmTriple.App.Views.Detection;

public partial class DetectionMonitorView : UserControl
{
    public DetectionMonitorView()
    {
        InitializeComponent();

        var renderControl = new RenderControl();
        VmImageHost.Child = renderControl;
    }
}