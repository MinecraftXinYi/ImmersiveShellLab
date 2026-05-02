using System.Runtime.InteropServices;

namespace ManagedImmersiveShellApi.ABI;

[StructLayout(LayoutKind.Sequential)]
public struct PROCESS_UICONTEXT_INFORMATION
{
    public PROCESS_UICONTEXT Context;
    public PROCESS_UI_FLAGS flags;
}
