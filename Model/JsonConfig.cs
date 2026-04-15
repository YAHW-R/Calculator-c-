using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Calculadora.Model
{
    public static class JsonConfig
    {
        private static string _JsonPath = "Config.json";
        private static Config _DefalutConfig =  new Config() { CsvPath="Calculadora.Data", AnsKey=Key.A, DLoadKey=Key.C, LenguajeType = LenguageType.English };

        public static Config GetConfig()
        {
            if (!File.Exists(_JsonPath)) return _DefalutConfig;
            Config? config;

            using (StreamReader sr = new StreamReader(_JsonPath))
            {
                var json = sr.ReadToEnd();
                config = JsonSerializer.Deserialize<Config>(json);
            }

            if(config == null) return _DefalutConfig;
            else return config;
        }

        public static void SetConfig(Config config)
        {
            if (!File.Exists(_JsonPath))
            {
                File.WriteAllText(_JsonPath, string.Empty);
            }

            string? json = JsonSerializer.Serialize(config);
            using (StreamWriter writer = new(_JsonPath))
            {
                writer.Write(json);
            }
        }

        public static void SetDefaultConfig()
        {
            if (!File.Exists(_JsonPath))
            {
                File.WriteAllText(_JsonPath, string.Empty);
            }
            string? json = JsonSerializer.Serialize(_DefalutConfig);
            using (StreamWriter writer = new(_JsonPath))
            {
                writer.Write(json);
            }
        }
    }
}
