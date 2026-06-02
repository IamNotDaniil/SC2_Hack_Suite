using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using EasyHook;

namespace SC2Injector
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("[SC2 Injector] Starting...");
            
            Process[] processes = Process.GetProcessesByName("SC2_x64");
            if (processes.Length == 0)
            {
                Console.WriteLine("[ERROR] SC2_x64.exe not running");
                Console.ReadKey();
                return;
            }
            
            Process target = processes[0];
            string dllPath = Path.GetFullPath(@"..\2_Core_Hack\bin\Release\CoreHack.dll");
            
            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"[ERROR] CoreHack.dll not found");
                Console.ReadKey();
                return;
            }
            
            try
            {
                RemoteHooking.Inject(target.Id, InjectionOptions.Default, dllPath, dllPath, null);
                Console.WriteLine($"[SUCCESS] Injected into PID: {target.Id}");
                Thread.Sleep(2000);
                
                string integrationDll = Path.GetFullPath(@"..\5_Integration\bin\Release\Integration.dll");
                if (File.Exists(integrationDll))
                {
                    RemoteHooking.Inject(target.Id, InjectionOptions.Default, integrationDll, integrationDll, null);
                    Console.WriteLine("[SUCCESS] Integration module injected");
                }
                
                Console.WriteLine("Press any key to eject...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }
}
