using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace SC2Core
{
    public class UnitManager
    {
        public struct SC2Unit
        {
            public long Pointer;
            public int UnitType;
            public float X;
            public float Y;
            public float Z;
            public int PlayerID;
            public int Health;
        }
        
        private Process _gameProcess;
        private IntPtr _baseAddress;
        private MemoryReader _memoryReader;
        
        private const long OFFSET_UNIT_TABLE = 0x1A4B820;
        private const long OFFSET_UNIT_TYPE = 0xBC;
        private const long OFFSET_COORDINATES = 0x1C0;
        private const long OFFSET_PLAYER_ID = 0x20;
        private const long OFFSET_NEXT_UNIT = 0x28;
        
        public UnitManager(MemoryReader reader)
        {
            _memoryReader = reader;
            _gameProcess = Process.GetProcessesByName("SC2_x64")[0];
            _baseAddress = _gameProcess.MainModule.BaseAddress;
        }
        
        public List<SC2Unit> GetAllUnits()
        {
            List<SC2Unit> units = new List<SC2Unit>();
            
            long unitTablePtr = _baseAddress.ToInt64() + OFFSET_UNIT_TABLE;
            byte[] bufferPtr = _memoryReader.ReadBytes(new IntPtr(unitTablePtr), 8);
            long currentUnitPtr = BitConverter.ToInt64(bufferPtr, 0);
            
            int maxUnits = 5000;
            int count = 0;
            
            while (currentUnitPtr != 0 && count < maxUnits)
            {
                SC2Unit unit = new SC2Unit();
                unit.Pointer = currentUnitPtr;
                
                int unitType = _memoryReader.ReadInt32(new IntPtr(currentUnitPtr + OFFSET_UNIT_TYPE));
                unit.UnitType = unitType;
                
                byte[] coordData = _memoryReader.ReadBytes(new IntPtr(currentUnitPtr + OFFSET_COORDINATES), 12);
                unit.X = BitConverter.ToSingle(coordData, 0);
                unit.Y = BitConverter.ToSingle(coordData, 4);
                unit.Z = BitConverter.ToSingle(coordData, 8);
                
                unit.PlayerID = _memoryReader.ReadInt32(new IntPtr(currentUnitPtr + OFFSET_PLAYER_ID));
                
                units.Add(unit);
                
                byte[] nextData = _memoryReader.ReadBytes(new IntPtr(currentUnitPtr + OFFSET_NEXT_UNIT), 8);
                currentUnitPtr = BitConverter.ToInt64(nextData, 0);
                count++;
            }
            
            return units;
        }
        
        public List<SC2Unit> GetHighValueTargets()
        {
            List<SC2Unit> targets = new List<SC2Unit>();
            foreach(var unit in GetAllUnits())
            {
                if((unit.UnitType == 600 || unit.UnitType == 710 || unit.UnitType == 788) && unit.PlayerID != 0)
                {
                    targets.Add(unit);
                    Console.WriteLine($"[HVT]: Found at X:{unit.X:F1} Y:{unit.Y:F1}");
                }
            }
            return targets;
        }
    }
}
