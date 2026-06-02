using System;

namespace SC2Experimental
{
    public class AutoExpand
    {
        private bool _autoExpandActive = true;
        
        public AutoExpand()
        {
            Console.WriteLine("[AutoExpand] Automatic base expansion enabled");
        }
        
        public void CheckAndExpand()
        {
            if(_autoExpandActive)
            {
                // Logic to detect mineral fields and build command center
                Console.WriteLine("[AutoExpand] Scanning for new expansion locations");
            }
        }
    }
}
