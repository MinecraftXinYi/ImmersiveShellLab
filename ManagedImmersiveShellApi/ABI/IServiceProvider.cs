using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi.ABI;

[GeneratedComInterface]
[Guid("6d5140c1-7436-11ce-8034-00aa006009fa")]
public unsafe partial interface IServiceProvider
{
    void QueryService(ref Guid guidService, ref Guid riid, out void* ppvObject);
}
