using System;
using System.IO;
using EmployeeMonitor.Models;
using Newtonsoft.Json;

namespace EmployeeMonitor.Services
{
    public class ConfigService
    {
        private readonly string _configPath;
        private AppSettings _settings = null!;

        public AppSettings Settings => _settings;

        public ConfigService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appData, "EmployeeMonitor");
            Directory.CreateDirectory(appFolder);
            _configPath = Path.Combine(appFolder, "appsettings.json");

            Load();
        }

        public void Load()
        {
            if (File.Exists(_configPath))
            {
                var json = File.ReadAllText(_configPath);
                _settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
            else
            {
                _settings = new AppSettings();
                Save();
            }
        }

        public void Save()
        {
            var json = JsonConvert.SerializeObject(_settings, Formatting.Indented);
            File.WriteAllText(_configPath, json);
        }

        public bool IsConfigured()
        {
            return !string.IsNullOrWhiteSpace(_settings.Email.SenderEmail)
                && !string.IsNullOrWhiteSpace(_settings.Email.SenderPassword)
                && !string.IsNullOrWhiteSpace(_settings.Email.RecipientEmail);
        }

        public string GetConfigPath() => _configPath;
    }
}
