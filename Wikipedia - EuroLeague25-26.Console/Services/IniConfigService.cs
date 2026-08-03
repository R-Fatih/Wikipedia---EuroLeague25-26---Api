namespace Wikipedia___EuroLeague25_26.Console.Services
{
    public class IniConfigService
    {
        private readonly Dictionary<string, Dictionary<string, string>> _iniData = new(StringComparer.OrdinalIgnoreCase);

        public IniConfigService(string filePath)
        {
            if (File.Exists(filePath))
            {
                ParseFile(filePath);
            }
        }

        private void ParseFile(string filePath)
        {
            string currentSection = "Global";
            foreach (var line in File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#") || trimmed.StartsWith(";"))
                    continue;

                if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                {
                    currentSection = trimmed[1..^1].Trim();
                    if (!_iniData.ContainsKey(currentSection))
                    {
                        _iniData[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    }
                }
                else
                {
                    var splitIndex = trimmed.IndexOf('=');
                    if (splitIndex > 0)
                    {
                        var key = trimmed[..splitIndex].Trim();
                        var val = trimmed[(splitIndex + 1)..].Trim();

                        if (!_iniData.ContainsKey(currentSection))
                        {
                            _iniData[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        }
                        _iniData[currentSection][key] = val;
                    }
                }
            }
        }

        public string Get(string section, string key, string defaultValue = "")
        {
            if (_iniData.TryGetValue(section, out var sectionDict) && sectionDict.TryGetValue(key, out var value))
            {
                return value;
            }
            return defaultValue;
        }

        public int GetInt(string section, string key, int defaultValue = 0)
        {
            var strVal = Get(section, key);
            return int.TryParse(strVal, out int result) ? result : defaultValue;
        }
    }
}
