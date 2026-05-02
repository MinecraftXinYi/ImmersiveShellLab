using System.Runtime.InteropServices;

namespace ManagedImmersiveShellApi.ABI;

internal static partial class ProcessThreadsApi
{
    [LibraryImport("KernelBase.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial nint GetCurrentProcess();
}
