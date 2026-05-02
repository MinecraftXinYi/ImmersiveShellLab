using ManagedImmersiveShellApi.ABI;

namespace ManagedImmersiveShellApi;

public class ImmersiveShellController
{
    internal readonly IImmersiveShellController _ComInstance;

    internal ImmersiveShellController(IImmersiveShellController comInstance)
        => _ComInstance = comInstance;

    public void Start()
        => _ComInstance.Start();

    public void Stop(nint arg)
        => _ComInstance.Stop(arg);

    public void SetCreationBehavior(nint arg)
        => _ComInstance.SetCreationBehavior(arg);
}
