using System;
using System.IO;
using System.Text.Json;

namespace SC2Integration
{
    public class ConfigManager
    {
        public class HackConfig
        {
            public bool EnableFogRemover { get; set; } = true;
            public bool EnableMapOverlay { get; set; } = true;
            public bool EnableAutoSplit { get; set; } = true;
            public bool EnablePriorityTargeting { get; set; } = true;
            public bool EnableObserverScout { get; set; } = true;
            public bool EnableAutoProduction { get; set; } = true;
            public int UpdateIntervalMs { get; set; } = 100;
        }
        
        private string _configPath = "config.json";
        
        public HackConfig LoadConfig()
        {
            if(File.Exists(_configPath))
            {
                string json = File.ReadAllText(_configPath);
                return JsonSerializer.Deserialize<HackConfig>(json);
            }
            else
            {
                var config = new HackConfig();
                SaveConfig(config);
                return config;
            }
        }
        
        public void SaveConfig(HackConfig config)
        {
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_configPath, json);
        }
    }
}
