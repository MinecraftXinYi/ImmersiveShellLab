using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi.ABI;

[GeneratedComInterface]
[Guid("d6948331-eaf5-4365-86ac-d8d1d03b4600")]
public partial interface IImmersiveShellController
{
    void Start();

    void Stop(nint arg);

    void SetCreationBehavior(nint arg);
}
