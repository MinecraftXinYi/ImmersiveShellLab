using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace ManagedImmersiveShellApi.ABI;

[GeneratedComInterface]
[Guid("914d9b3a-5e53-4e14-bbba-46062acb35a4")]
public partial interface IImmersiveShellHookService
{
    void Register(); //TODO: args

    void Unregister(uint cookie);

    void PostShellHookMessage(nint wparam, nint lparam);

    void SetTargetWindowForSerialization(nint hwnd);

    void PostShellHookMessageWithSerialization(); //TODO: args

    void UpdateWindowApplicationId(nint hwnd, [MarshalAs(UnmanagedType.LPWStr)] string pszAppid);

    void HandleWindowReplacement(nint hwndOld, nint hwndNew);

    [return: MarshalAs(UnmanagedType.Bool)]
    bool IsExecutionOnSerializedThread();
}
