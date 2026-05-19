using System;
using System.Drawing;
using System.Windows.Forms;

namespace XcmTriple.App.Controls;

public class RenderControl : UserControl
{
    public VMControls.Winform.Release.VmRenderControl vmRenderControl1;

    public RenderControl()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        vmRenderControl1 = new VMControls.Winform.Release.VmRenderControl
        {
            BackColor = Color.Black,
            CoordinateInfoVisible = true,
            Dock = DockStyle.Fill,
            Location = new Point(0, 0),
            ModuleSource = null,
            Name = "vmRenderControl1",
            Size = new Size(800, 600),
            TabIndex = 0
        };

        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(vmRenderControl1);
        Name = "RenderControl";
        Size = new Size(800, 600);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            vmRenderControl1?.Dispose();
        }
        base.Dispose(disposing);
    }
}