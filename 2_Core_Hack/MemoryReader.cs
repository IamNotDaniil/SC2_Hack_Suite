using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SC2Core
{
    public class MemoryReader
    {
        private Process _gameProcess;
        private IntPtr _processHandle;
        
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);
        
        [DllImport("kernel32.dll")]
        static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);
        
        const uint PROCESS_VM_READ = 0x0010;
        const uint PROCESS_QUERY_INFORMATION = 0x0400;
        
        public MemoryReader()
        {
            _gameProcess = Process.GetProcessesByName("SC2_x64")[0];
            _processHandle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, _gameProcess.Id);
        }
        
        public byte[] ReadBytes(IntPtr address, int size)
        {
            byte[] buffer = new byte[size];
            IntPtr bytesRead;
            ReadProcessMemory(_processHandle, address, buffer, size, out bytesRead);
            return buffer;
        }
        
        public int ReadInt32(IntPtr address)
        {
            return BitConverter.ToInt32(ReadBytes(address, 4), 0);
        }
        
        public float ReadFloat(IntPtr address)
        {
            return BitConverter.ToSingle(ReadBytes(address, 4), 0);
        }
        
        public long ReadInt64(IntPtr address)
        {
            return BitConverter.ToInt64(ReadBytes(address, 8), 0);
        }
        
        public IntPtr GetProcessHandle() => _processHandle;
    }
}
