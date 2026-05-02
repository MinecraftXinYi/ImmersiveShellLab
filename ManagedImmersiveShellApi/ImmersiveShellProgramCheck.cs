using ManagedImmersiveShellApi.ABI;

namespace ManagedImmersiveShellApi;

public static class ImmersiveShellProgramCheck
{
    public static bool IsCurrentProcessImmersiveShellHostAllowed
    {
        get
        {
            nint hCurProc = ProcessThreadsApi.GetCurrentProcess();
            try
            {
                return WinUserImrsivProcApi.IsImmersiveProcess(hCurProc);
            }
            catch (TypeLoadException)
            {
                ProcessUIContextApi.NtUserGetProcessUIContextInformation(hCurProc, out PROCESS_UICONTEXT_INFORMATION pProcInfo);
                return pProcInfo.Context == PROCESS_UICONTEXT.PROCESS_UICONTEXT_IMMERSIVE || pProcInfo.Context == PROCESS_UICONTEXT.PROCESS_UICONTEXT_IMMERSIVE_BROKER;
            }
        }
    }
}
