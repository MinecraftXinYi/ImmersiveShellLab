using ManagedImmersiveShellApi;
using System.Runtime.InteropServices;
using Windows.Win32;

namespace ImmersiveShellAdapter;

internal static class DllHost
{
    [UnmanagedCallersOnly(EntryPoint = "DllProcessAttach")]
    public static void DllMain(nint hModule)
    {
        PInvoke.AllocConsole();
        Console.WriteLine($"IsImmersiveProcess: {ImmersiveShellProgramCheck.IsCurrentProcessImmersiveShellHostAllowed}");
        Console.ReadKey();
        try
        {
            HookService.IAMKey = ulong.Parse(Environment.GetEnvironmentVariable("$IAMKey")!);
            Thread thread = new(() =>
            {
                ImmersiveShellBuilder shellBuilder = ImmersiveShellBuilder.Get();
                Console.WriteLine(shellBuilder);
                Console.ReadKey();
                HookService.LoadHook();
                ShellWindowApi.NtUserAcquireIAMKey(out ulong key);
                Console.WriteLine(key);
                TaskmanForm taskman = new();
                ShellWindowApi.SetTaskmanWindow(taskman.Handle);
                ImmersiveShellController shellController = shellBuilder.CreateImmersiveShellController();
                Console.WriteLine(shellController);
                Console.ReadKey();
                shellController.Start();
                Console.WriteLine("...");
                taskman.HookService = ImmersiveShellHookService.Get();
                Application.Run();
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Thread thread = new(() =>
            {
                ImmersiveShellBuilder shellBuilder = ImmersiveShellBuilder.Get();
                Console.WriteLine(shellBuilder);
                Console.ReadKey();
                ProgmanForm progman = new();
                ShellWindowApi.SetShellWindow(progman.Handle);
                TaskmanForm taskman = new();
                ShellWindowApi.SetTaskmanWindow(taskman.Handle);
                ImmersiveShellController shellController = shellBuilder.CreateImmersiveShellController();
                Console.WriteLine(shellController);
                Console.ReadKey();
                shellController.Start();
                Console.WriteLine("...");
                taskman.HookService = ImmersiveShellHookService.Get();
                Application.Run();
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }
    }
}
