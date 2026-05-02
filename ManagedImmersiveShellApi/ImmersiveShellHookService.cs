using ManagedImmersiveShellApi.ABI;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi;

public unsafe class ImmersiveShellHookService
{
    internal readonly IImmersiveShellHookService _ComInstance;

    internal ImmersiveShellHookService(IImmersiveShellHookService comInstance)
        => _ComInstance = comInstance;

    public static ImmersiveShellHookService Get()
    {
        Guid clsid = typeof(CImmersiveShell).GUID;
        Guid iid1 = typeof(ABI.IServiceProvider).GUID;
        Marshal.ThrowExceptionForHR(CombaseApi.CoCreateInstance(ref clsid, null, CombaseApi.CLSCTX_INPROC_SERVER, ref iid1, out void* pServiceProvider));
        Guid sid = new(ImmersiveShellServiceGuid.SID_ImmersiveShellHookService);
        Guid iid2 = typeof(IImmersiveShellHookService).GUID;
        ComInterfaceMarshaller<ABI.IServiceProvider>.ConvertToManaged(pServiceProvider)!.QueryService(ref sid, ref iid2, out void* pImmersiveShellHookService);
        return new(ComInterfaceMarshaller<IImmersiveShellHookService>.ConvertToManaged(pImmersiveShellHookService)!);
    }

    public void PostShellHookMessage(nint wparam, nint lparam)
        => _ComInstance.PostShellHookMessage(wparam, lparam);

    public void SetTargetWindowForSerialization(nint hwnd)
        => _ComInstance.SetTargetWindowForSerialization(hwnd);
}
