using System;
using System.Runtime.InteropServices;

namespace SC2Injector
{
    public static class NativeMethods
    {
        [DllImport("kernel32.dll")]
        public static extern IntPtr GetModuleHandle(string lpModuleName);
        
        [DllImport("kernel32.dll")]
        public static extern bool VirtualProtect(IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);
        
        public const uint PAGE_EXECUTE_READWRITE = 0x40;
    }
}
