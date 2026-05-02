using ManagedImmersiveShellApi.ABI;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi;

public unsafe class ImmersiveShellBuilder
{
    internal readonly IImmersiveShellBuilder _ComInstance;

    internal ImmersiveShellBuilder(IImmersiveShellBuilder comInstance)
        => _ComInstance = comInstance;

    public static ImmersiveShellBuilder Get()
    {
        Guid clsid = typeof(CImmersiveShellBuilder).GUID;
        Guid iid = typeof(IImmersiveShellBuilder).GUID;
        Marshal.ThrowExceptionForHR(CombaseApi.CoCreateInstance(ref clsid, null, CombaseApi.CLSCTX_INPROC_SERVER, ref iid, out void* pImmersiveShellBuilder));
        return new(ComInterfaceMarshaller<IImmersiveShellBuilder>.ConvertToManaged(pImmersiveShellBuilder)!);
    }

    public ImmersiveShellController CreateImmersiveShellController()
        => new(ComInterfaceMarshaller<IImmersiveShellController>.ConvertToManaged(_ComInstance.CreateImmersiveShellController())!);
}
