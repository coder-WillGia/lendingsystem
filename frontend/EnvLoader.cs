using System;
using System.IO;

namespace LendingSystem.Frontend
{
    public static class EnvLoader
    {
        public static void Load()
        {
            var currentDirectory = AppContext.BaseDirectory;
            string? envFilePath = null;

            // Traverse up to find the .env file in the frontend workspace
            while (!string.IsNullOrEmpty(currentDirectory))
            {
                var potentialPath = Path.Combine(currentDirectory, ".env");
                if (File.Exists(potentialPath))
                {
                    envFilePath = potentialPath;
                    break;
                }
                currentDirectory = Path.GetDirectoryName(currentDirectory);
            }

            if (envFilePath == null)
            {
                return;
            }

            foreach (var line in File.ReadAllLines(envFilePath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex == -1)
                    continue;

                var key   = line.Substring(0, separatorIndex).Trim();
                var value = line.Substring(separatorIndex + 1).Trim();

                // Remove surrounding quotes if present
                if (value.StartsWith("\"") && value.EndsWith("\"") && value.Length >= 2)
                {
                    value = value.Substring(1, value.Length - 2);
                }
                else if (value.StartsWith("'") && value.EndsWith("'") && value.Length >= 2)
                {
                    value = value.Substring(1, value.Length - 2);
                }

                if (!string.IsNullOrEmpty(key))
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }
    }
}
