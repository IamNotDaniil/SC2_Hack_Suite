using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using SC2Core;
using SC2AI;
using SC2Experimental;

namespace SC2Integration
{
    public class HackOrchestrator
    {
        private FogRemover _fogRemover;
        private MemoryReader _memoryReader;
        private UnitManager _unitManager;
        private MapOverlay _mapOverlay;
        private InputSimulator _inputSimulator;
        private UnitClassifier _classifier;
        private AutoSplitLogic _autoSplit;
        private PriorityTargeting _priorityTargeting;
        private ObserverGroup _observerGroup;
        private ProductionQueue _productionQueue;
        
        private bool _running = true;
        
        public HackOrchestrator()
        {
            Console.WriteLine("[Orchestrator] Starting all modules...");
            
            _fogRemover = new FogRemover();
            _memoryReader = new MemoryReader();
            _unitManager = new UnitManager(_memoryReader);
            _mapOverlay = new MapOverlay();
            _inputSimulator = new InputSimulator();
            _classifier = new UnitClassifier(@"Model\sc2_model.pb");
            _autoSplit = new AutoSplitLogic();
            _priorityTargeting = new PriorityTargeting();
            _observerGroup = new ObserverGroup();
            _productionQueue = new ProductionQueue();
            
            Console.WriteLine("[Orchestrator] All systems online");
        }
        
        public void Start()
        {
            Console.WriteLine("[Orchestrator] Hack suite ACTIVE - Full map reveal + AI automation");
            
            while(_running)
            {
                try
                {
                    // Update map overlay with enemy positions
                    var enemies = _unitManager.GetAllUnits().FindAll(u => u.PlayerID != 0);
                    List<PointF> positions = new List<PointF>();
                    foreach(var e in enemies)
                    {
                        positions.Add(new PointF(e.X, e.Y));
                    }
                    _mapOverlay.UpdateEnemyPositions(positions);
                    
                    // AI detection and split logic
                    var screenCapture = new ScreenCapture();
                    var screenshot = screenCapture.CaptureGameWindow();
                    if(screenshot != null)
                    {
                        var detections = _classifier.Detect(screenshot);
                        List<Point> marinePositions = new List<Point>();
                        Point? banelingPos = null;
                        
                        foreach(var det in detections)
                        {
                            if(det.name == "Marine")
                            {
                                marinePositions.Add(new Point(det.bounds.X + det.bounds.Width/2, det.bounds.Y + det.bounds.Height/2));
                            }
                            else if(det.name == "Baneling")
                            {
                                banelingPos = new Point(det.bounds.X + det.bounds.Width/2, det.bounds.Y + det.bounds.Height/2);
                            }
                            else if(det.name == "Carrier" || det.name == "Mothership")
                            {
                                _priorityTargeting.MarkTarget(det.bounds);
                            }
                        }
                        
                        if(banelingPos.HasValue && marinePositions.Count > 1)
                        {
                            _autoSplit.ExecuteSplit(marinePositions, banelingPos.Value);
                        }
                        
                        _priorityTargeting.AttackHighestPriority();
                        screenshot.Dispose();
                    }
                    
                    _observerGroup.Update();
                    _productionQueue.Update();
                    
                    Thread.Sleep(100);
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"[Orchestrator Error] {ex.Message}");
                }
            }
        }
        
        public void Stop()
        {
            _running = false;
            _fogRemover?.Dispose();
            _mapOverlay?.Dispose();
        }
    }
}
