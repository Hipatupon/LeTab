using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using LeTab.Models;

namespace LeTab.Services
{
    public class SettingsManager
    {
        private readonly string _settingsFilePath;

        public SettingsManager()
            : this(GetDefaultSettingsPath())
        {
        }

        public SettingsManager(string settingsFilePath)
        {
            _settingsFilePath = settingsFilePath;
        }

        public static string GetDefaultSettingsPath()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "LeTab", "settings.json");
        }

        public string SettingsFilePath
        {
            get { return _settingsFilePath; }
        }

        public AppSettings Load()
        {
            AppSettings settings = new AppSettings();
            settings.Language = Localization.DetectDefaultLanguage();
            try
            {
                if (!File.Exists(_settingsFilePath))
                {
                    return settings;
                }

                string json = File.ReadAllText(_settingsFilePath, Encoding.UTF8);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                Dictionary<string, object> dict = serializer.Deserialize<Dictionary<string, object>>(json);
                if (dict == null)
                {
                    return settings;
                }

                int visibleCount;
                if (TryGetInt(dict, "visible_page_count", out visibleCount))
                {
                    settings.VisiblePageCount = visibleCount;
                }

                bool isManual;
                if (TryGetBool(dict, "page_step_is_manual", out isManual))
                {
                    settings.PageStepIsManual = isManual;
                }

                int pageStep;
                if (TryGetInt(dict, "page_step", out pageStep))
                {
                    settings.PageStep = pageStep;
                }

                object themeObj;
                if (dict.TryGetValue("theme", out themeObj) && themeObj != null)
                {
                    settings.Theme = themeObj.ToString();
                }

                object langObj;
                if (dict.TryGetValue("language", out langObj) && langObj != null)
                {
                    settings.Language = langObj.ToString();
                }

                settings.Normalize();
            }
            catch
            {
                settings = new AppSettings();
            }

            return settings;
        }

        public void Save(AppSettings settings)
        {
            if (settings == null)
            {
                return;
            }

            settings.Normalize();

            try
            {
                string dir = Path.GetDirectoryName(_settingsFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                Dictionary<string, object> dict = new Dictionary<string, object>();
                dict["visible_page_count"] = settings.VisiblePageCount;
                dict["page_step"] = settings.PageStep;
                dict["page_step_is_manual"] = settings.PageStepIsManual;
                dict["theme"] = settings.Theme;
                dict["language"] = settings.Language;

                JavaScriptSerializer serializer = new JavaScriptSerializer();
                string json = serializer.Serialize(dict);

                string tempPath = _settingsFilePath + ".tmp." + Guid.NewGuid().ToString("N");
                File.WriteAllText(tempPath, json, new UTF8Encoding(false));

                if (File.Exists(_settingsFilePath))
                {
                    File.Delete(_settingsFilePath);
                }
                File.Move(tempPath, _settingsFilePath);
            }
            catch
            {
                // Ayarlar yazılamazsa uygulama çalışmaya devam etsin.
            }
        }

        private static bool TryGetInt(Dictionary<string, object> dict, string key, out int value)
        {
            value = 0;
            object raw;
            if (!dict.TryGetValue(key, out raw) || raw == null)
            {
                return false;
            }

            try
            {
                value = Convert.ToInt32(raw);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryGetBool(Dictionary<string, object> dict, string key, out bool value)
        {
            value = false;
            object raw;
            if (!dict.TryGetValue(key, out raw) || raw == null)
            {
                return false;
            }

            try
            {
                value = Convert.ToBoolean(raw);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
