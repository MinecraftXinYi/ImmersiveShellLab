using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi.ABI;

[GeneratedComInterface]
[Guid("1c56b3e4-e6ea-4ced-8a74-73b72c6bd435")]
public unsafe partial interface IImmersiveShellBuilder
{
    void* CreateImmersiveShellController();
}
