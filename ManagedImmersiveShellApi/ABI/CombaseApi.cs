using System.Runtime.InteropServices;

namespace ManagedImmersiveShellApi.ABI;

internal unsafe static partial class CombaseApi
{
    internal const uint CLSCTX_INPROC_SERVER = 0x00000001;

    [LibraryImport("combase.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int CoCreateInstance(ref Guid rclsid, void* pUnkOuter, uint dwClsContext, ref Guid riid, out void* ppv);
}
