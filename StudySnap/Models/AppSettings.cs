/* Ryan Morov
 * [student ID removed]
 * Project - Flashcard Study App
 */
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudySnap.Models
{
    /// <summary>
    /// Handles persistent application settings, including API keys.
    /// </summary>
    public class AppSettings
    {
        private const string SettingsFilePath = "Data/settings.json";

        /// <summary>
        /// OpenAI API key for flashcard generation. Only kept in memory; the file holds <see cref="ProtectedApiKey"/>.
        /// </summary>
        [JsonIgnore]
        public string OpenAIApiKey { get; set; } = string.Empty;

        /// <summary>
        /// The API key as saved: encrypted by Windows, so only this Windows account on this computer can read it.
        /// </summary>
        [JsonInclude]
        internal string? ProtectedApiKey { get; private set; }

        /// <summary>
        /// Loads settings from the settings file.
        /// </summary>
        /// <returns>AppSettings object with stored values or defaults</returns>
        public static AppSettings Load()
        {
            if (!File.Exists(SettingsFilePath))
                return new AppSettings();

            try
            {
                string json = File.ReadAllText(SettingsFilePath);
                AppSettings settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                settings.OpenAIApiKey = Decrypt(settings.ProtectedApiKey);

                // Version 1.0.1 and earlier saved the key as plain text. Encrypt it as soon as it is found.
                using JsonDocument saved = JsonDocument.Parse(json);
                if (saved.RootElement.TryGetProperty(nameof(OpenAIApiKey), out JsonElement plainKey))
                {
                    if (!settings.HasApiKey)
                        settings.OpenAIApiKey = plainKey.GetString() ?? string.Empty;
                    settings.Save();
                }

                return settings;
            }
            catch
            {
                return new AppSettings();
            }
        }

        /// <summary>
        /// Saves the current settings to the settings file.
        /// </summary>
        public void Save()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            ProtectedApiKey = Encrypt(OpenAIApiKey);
            string json = JsonSerializer.Serialize(this);
            File.WriteAllText(SettingsFilePath, json);
        }

        private static string? Encrypt(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            byte[] encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(key), null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encrypted);
        }

        private static string Decrypt(string? savedKey)
        {
            if (string.IsNullOrEmpty(savedKey))
                return string.Empty;

            try
            {
                byte[] key = ProtectedData.Unprotect(Convert.FromBase64String(savedKey), null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(key);
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException)
            {
                // Saved on another computer or Windows account. The app asks for the key again.
                return string.Empty;
            }
        }

        /// <summary>
        /// Checks if an OpenAI API key has been configured.
        /// </summary>
        public bool HasApiKey => !string.IsNullOrWhiteSpace(OpenAIApiKey);
    }
}