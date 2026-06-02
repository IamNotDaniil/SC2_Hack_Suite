using System;
using System.Runtime.InteropServices;

namespace SC2Integration
{
    public class HotkeyHandler
    {
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(int vKey);
        
        public enum Keys
        {
            F1 = 0x70,
            F2 = 0x71,
            F3 = 0x72,
            F4 = 0x73,
            F5 = 0x74
        }
        
        public bool IsKeyPressed(Keys key)
        {
            return (GetAsyncKeyState((int)key) & 0x8000) != 0;
        }
        
        public Keys? GetPressedHotkey()
        {
            foreach(Keys key in Enum.GetValues(typeof(Keys)))
            {
                if(IsKeyPressed(key))
                    return key;
            }
            return null;
        }
    }
}
