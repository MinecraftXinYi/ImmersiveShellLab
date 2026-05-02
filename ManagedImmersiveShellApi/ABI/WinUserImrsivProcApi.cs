using System.Runtime.InteropServices;

namespace ManagedImmersiveShellApi.ABI;

public static partial class WinUserImrsivProcApi
{
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool IsImmersiveProcess(nint hProcess);
}
