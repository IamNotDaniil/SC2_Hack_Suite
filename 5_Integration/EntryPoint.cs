using System;
using System.Threading;

namespace SC2Integration
{
    public class EntryPoint
    {
        private static HackOrchestrator _orchestrator;
        
        public static void Main()
        {
            Console.WriteLine("SC2 Hack Suite - Integration Module");
            Console.WriteLine("====================================");
            
            _orchestrator = new HackOrchestrator();
            
            Thread hackThread = new Thread(() => _orchestrator.Start());
            hackThread.Start();
            
            Console.WriteLine("Press Enter to stop...");
            Console.ReadLine();
            
            _orchestrator.Stop();
        }
    }
}
