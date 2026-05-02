using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Windowing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CustomImrsivShellHost
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Activated += OnLoaded;
        }

        private void OnLoaded(object sender, WindowActivatedEventArgs e)
        {
            AppWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
            ShellWindowApi.SetShellWindow((nint)AppWindow.Id.Value);
            if (ShellWindowApi.NtUserAcquireIAMKey(out ulong key))
                InfoBlock1.Text = $"IAMKey: {key}";
            Activated -= OnLoaded;
        }
    }
}
