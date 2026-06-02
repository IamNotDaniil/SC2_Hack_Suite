using System;

namespace SC2Experimental
{
    public class SmartHarass
    {
        private bool _harassActive = true;
        
        public SmartHarass()
        {
            Console.WriteLine("[SmartHarass] Harassment logic active");
        }
        
        public void FindWeakPoints()
        {
            if(_harassActive)
            {
                // Identify undefended mineral lines or workers
                Console.WriteLine("[SmartHarass] Targeting vulnerable enemy workers");
            }
        }
    }
}
