using System;
using System.IO;
using TensorFlow;

namespace SC2AI
{
    public class TFModelLoader
    {
        private TFGraph _graph;
        private TFSession _session;
        
        public TFModelLoader(string modelPath)
        {
            _graph = new TFGraph();
            byte[] modelBytes = File.ReadAllBytes(modelPath);
            _graph.Import(new TFBuffer(modelBytes));
            _session = new TFSession(_graph);
            Console.WriteLine("[TFModel] Loaded successfully");
        }
        
        public TFSession GetSession() => _session;
        public TFGraph GetGraph() => _graph;
    }
}
