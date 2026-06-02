using System;
using System.Collections.Generic;

namespace SC2Experimental
{
    public class ObserverGroup
    {
        private List<string> _observers = new List<string>();
        private bool _autoScout = true;
        
        public ObserverGroup()
        {
            Console.WriteLine("[ObserverGroup] Initialized - Auto scouting active");
        }
        
        public void Update()
        {
            if(_autoScout)
            {
                // Logic to send observers to scout enemy base
                Console.WriteLine("[ObserverGroup] Scouting enemy positions");
            }
        }
        
        public void ToggleScout() => _autoScout = !_autoScout;
    }
}
