using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;

namespace SC2AI
{
    public class AutoSplitLogic
    {
        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);
        
        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        
        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int X, int Y);
        
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        private const uint KEYEVENTF_KEYDOWN = 0x0000;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        
        public void ExecuteSplit(List<Point> marinePositions, Point banelingCenter)
        {
            if(marinePositions.Count < 2) return;
            
            // Select all units (Ctrl+A)
            keybd_event(0x11, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            keybd_event(0x41, 0, KEYEVENTF_KEYDOWN, UIntPtr.Zero);
            keybd_event(0x41, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            keybd_event(0x11, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
            
            Thread.Sleep(20);
            
            // Split directions away from baneling
            Point[] directions = new Point[]
            {
                new Point(banelingCenter.X - 200, banelingCenter.Y - 200),
                new Point(banelingCenter.X + 200, banelingCenter.Y - 200),
                new Point(banelingCenter.X - 200, banelingCenter.Y + 200),
                new Point(banelingCenter.X + 200, banelingCenter.Y + 200)
            };
            
            foreach(Point dir in directions)
            {
                SetCursorPos(dir.X, dir.Y);
                mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, UIntPtr.Zero);
                Thread.Sleep(10);
                mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, UIntPtr.Zero);
                Thread.Sleep(30);
            }
            
            Console.WriteLine($"[AutoSplit] Split executed against Baneling at ({banelingCenter.X},{banelingCenter.Y})");
        }
    }
}
