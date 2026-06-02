using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;

namespace SC2AI
{
    public class PriorityTargeting
    {
        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);
        
        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int X, int Y);
        
        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;
        
        private List<Rectangle> _targets = new List<Rectangle>();
        
        public void MarkTarget(Rectangle bounds)
        {
            _targets.Add(bounds);
        }
        
        public void AttackHighestPriority()
        {
            if(_targets.Count == 0) return;
            
            foreach(Rectangle target in _targets)
            {
                int centerX = target.X + target.Width / 2;
                int centerY = target.Y + target.Height / 2;
                
                SetCursorPos(centerX, centerY);
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
                Thread.Sleep(10);
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
                Thread.Sleep(100);
            }
            
            _targets.Clear();
            Console.WriteLine($"[PriorityTargeting] Attacked {_targets.Count} high value targets");
        }
    }
}
