using System.Windows.Controls;
using System.Windows.Forms.Integration;

namespace XcmTriple.App.Controls;

public class VmRenderHost : WindowsFormsHost
{
    public VmRenderHost()
    {
        var renderControl = new OCRDemoCs.RenderControl();
        Child = renderControl;
    }

    public void BindProcedure(object procedure)
    {
        if (Child is OCRDemoCs.RenderControl rc && rc.vmRenderControl1 != null)
        {
            rc.vmRenderControl1.ModuleSource = procedure;
        }
    }

    public void SetImageSource(object imageSource)
    {
        if (Child is OCRDemoCs.RenderControl rc && rc.vmRenderControl1 != null)
        {
            rc.vmRenderControl1.ImageSource = imageSource;
        }
    }
}