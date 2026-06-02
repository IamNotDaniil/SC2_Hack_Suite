using System;
using System.IO;

namespace SC2Integration
{
    public class Logger
    {
        private string _logPath = "SC2_Hack.log";
        
        public void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            Console.WriteLine(logEntry);
            File.AppendAllText(_logPath, logEntry + Environment.NewLine);
        }
        
        public void LogError(string error)
        {
            Log($"[ERROR] {error}");
        }
        
        public void LogSuccess(string message)
        {
            Log($"[SUCCESS] {message}");
        }
    }
}
