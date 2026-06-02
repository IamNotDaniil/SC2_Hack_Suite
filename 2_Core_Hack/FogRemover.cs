using System;
using System.Runtime.InteropServices;

namespace SC2Core
{
    public class FogRemover : IDisposable
    {
        private bool _fogRemoved = false;
        
        public FogRemover()
        {
            PatchFogShader();
        }
        
        private unsafe void PatchFogShader()
        {
            byte[] fogSignature = { 0x74, 0x2A, 0x48, 0x8B, 0x0D };
            IntPtr gameBase = GetModuleHandle("Game.dll");
            
            if (gameBase != IntPtr.Zero)
            {
                for (int i = 0; i < 0x5000000; i += 4)
                {
                    bool found = true;
                    for (int j = 0; j < fogSignature.Length; j++)
                    {
                        if (Marshal.ReadByte(gameBase, i + j) != fogSignature[j])
                        {
                            found = false;
                            break;
                        }
                    }
                    
                    if (found)
                    {
                        IntPtr patchAddr = IntPtr.Add(gameBase, i);
                        Marshal.WriteByte(patchAddr, 0xEB);
                        _fogRemoved = true;
                        Console.WriteLine($"[FogRemover] Patched at 0x{patchAddr:X}");
                        break;
                    }
                }
            }
            if(_fogRemoved) Console.WriteLine("[FogRemover] Fog of War DISABLED");
            else Console.WriteLine("[FogRemover] Patch failed");
        }
        
        [DllImport("kernel32.dll")]
        static extern IntPtr GetModuleHandle(string lpModuleName);
        
        public void Dispose() { }
    }
}
