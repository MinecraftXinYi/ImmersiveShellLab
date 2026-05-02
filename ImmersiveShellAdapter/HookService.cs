using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Windows.Win32;
using Detours = Microsoft.Detours.PInvoke;

namespace ImmersiveShellAdapter;

internal unsafe static class HookService
{
    internal static ulong IAMKey;

    internal static delegate* unmanaged[Stdcall]<ulong*, int> PtrOverridedNtUserAcquireIAMKey = &OverridedNtUserAcquireIAMKey;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    public static int OverridedNtUserAcquireIAMKey(ulong* pkey)
    {
        *pkey = IAMKey;
        return 0;
    }

    internal static void LoadHook()
    {
        NativeLibrary.TryGetExport(PInvoke.GetModuleHandle("win32u.dll"), "NtUserAcquireIAMKey", out nint procAddr);
        void* procAddr2 = procAddr.ToPointer();
        _ = Detours.DetourRestoreAfterWith();
        _ = Detours.DetourTransactionBegin();
        _ = Detours.DetourUpdateThread(PInvoke.GetCurrentThread());
        _ = Detours.DetourAttach(ref procAddr2, PtrOverridedNtUserAcquireIAMKey);
        _ = Detours.DetourTransactionCommit();
    }
}
