using System;
using System.Collections.Generic;

namespace SC2Experimental
{
    public class ProductionQueue
    {
        private Dictionary<string, int> _queue = new Dictionary<string, int>();
        private bool _autoProduce = true;
        
        public ProductionQueue()
        {
            _queue["Marine"] = 0;
            _queue["SCV"] = 0;
            _queue["Medic"] = 0;
            Console.WriteLine("[ProductionQueue] Auto-production active");
        }
        
        public void Update()
        {
            if(_autoProduce)
            {
                // Auto build units when resources available
                Console.WriteLine("[ProductionQueue] Checking production status");
            }
        }
        
        public void AddToQueue(string unitType, int count)
        {
            if(_queue.ContainsKey(unitType))
                _queue[unitType] += count;
            else
                _queue[unitType] = count;
        }
    }
}
