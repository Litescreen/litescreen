using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Text.Json;

namespace LitescreenCore.Config
{
    public class ConfigService
    {
        private readonly ILogger<ConfigService> _logger;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public ConfigService(ILogger<ConfigService> logger)
        {
            _logger = logger;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public static string GetAppDirectory()
        {
            var exePath = Environment.ProcessPath
                ?? throw new Exception("Could not determine application directory.");
            return Path.GetDirectoryName(exePath)
                ?? throw new Exception("Could not determine application directory.");
        }

        public static string GetAppDataDirectory()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                CoreConstants.PlatformName);
        }

        public static string GetConfigPath()
        {
            var appDirectory = GetAppDirectory();
            var localPath = Path.Combine(
                appDirectory,
                CoreConstants.ConfigFileName);

            if (File.Exists(localPath))
                return localPath;

            var appDataDirectory = GetAppDataDirectory();
            var appDataPath = Path.Combine(appDataDirectory, CoreConstants.ConfigFileName);

            if (File.Exists(appDataPath))
                return appDataPath;

            throw new Exception(
                "Could not find a config file in either the application directory or the AppData directory. Please initialize a config file."
                );
        }

        public static LitescreenConfig ReadConfig()
        {
            var configPath = GetConfigPath();
            var configJson = File.ReadAllText(configPath);

            return JsonSerializer.Deserialize<LitescreenConfig>(configJson)
                ?? throw new InvalidOperationException("Could not read config file.");
        }

        public static LitescreenConfigProfile GetActiveProfileConfig()
        {
            var config = ReadConfig();

            if (!config.Profiles.TryGetValue(config.ActiveProfile, out var profile)
                || profile is null)
            {
                throw new InvalidOperationException(
                    $"Active profile '{config.ActiveProfile}' does not exist or has no values.");
            }

            return profile;
        }

        public static CliConfig ValidateCliConfig(LitescreenConfigProfile configProfile)
        {
            // TODO Add validation.
            return configProfile.Cli ?? throw new InvalidOperationException("CLI config is null.");
        }

        public static ApiConfig ValidateApiConfig(LitescreenConfigProfile configProfile)
        {
            // TODO Add validation.
            return configProfile.Api ?? throw new InvalidOperationException("API config is null.");
        }

        public static ConsoleConfig ValidateConsoleConfig(LitescreenConfigProfile configProfile)
        {
            // TODO Add validation.
            return configProfile.Console ?? throw new InvalidOperationException("Console config is null.");
        }

        public static DesktopConfig ValidateDesktopConfig(LitescreenConfigProfile configProfile)
        {
            // TODO Add validation.
            return configProfile.Desktop ?? throw new InvalidOperationException("Desktop config is null.");
        }
    }
}
