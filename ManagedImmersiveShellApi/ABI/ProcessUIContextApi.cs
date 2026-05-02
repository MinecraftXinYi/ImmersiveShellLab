using System.Runtime.InteropServices;

namespace ManagedImmersiveShellApi.ABI;

public static partial class ProcessUIContextApi
{
    [LibraryImport("win32u.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool NtUserGetProcessUIContextInformation(nint hProcess, out PROCESS_UICONTEXT_INFORMATION pProcInfo);
}
