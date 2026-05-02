using ManagedImmersiveShellApi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Windows.Win32;

namespace ImmersiveShellAdapter;

public partial class TaskmanForm : Form
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ImmersiveShellHookService? HookService {  get; set; }

    private readonly uint shellhookMsg = PInvoke.RegisterWindowMessage("SHELLHOOK");

    public TaskmanForm()
    {
        InitializeComponent();
        ShellWindowApi.RegisterShellHookWindow(Handle);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == shellhookMsg && HookService != null)
        {
            bool handle = true;
            if (m.WParam == 12) HookService.SetTargetWindowForSerialization(m.LParam);
            else if (m.WParam == 0x32) handle = false;
            if (handle) HookService.PostShellHookMessage(m.WParam, m.LParam);
        }
        base.WndProc(ref m);
    }
}
