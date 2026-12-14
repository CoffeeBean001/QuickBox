using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuickBox.Models;

namespace QuickBox.Services
{
    public static class Store
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() },
            PropertyNameCaseInsensitive = true
        };

        public static AppData Load()
        {
            try
            {
                if (!File.Exists(AppPaths.DataFile)) return new AppData();
                var json = File.ReadAllText(AppPaths.DataFile);
                if (string.IsNullOrWhiteSpace(json)) return new AppData();
                return JsonSerializer.Deserialize<AppData>(json, Options) ?? new AppData();
            }
            catch (Exception ex)
            {
                AppPaths.Log("读取配置失败：" + ex);
                TryBackupBrokenFile();
                return new AppData();
            }
        }

        private static void TryBackupBrokenFile()
        {
            try
            {
                if (File.Exists(AppPaths.DataFile))
                    File.Copy(AppPaths.DataFile,
                        AppPaths.DataFile + ".broken-" + DateTime.Now.ToString("yyyyMMddHHmmss"), true);
            }
            catch { }
        }

        public static void Save(AppData data)
        {
            try
            {
                var tmp = AppPaths.DataFile + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(data, Options));
                File.Copy(tmp, AppPaths.DataFile, true);
                File.Delete(tmp);
            }
            catch (Exception ex)
            {
                AppPaths.Log("保存配置失败：" + ex);
            }
        }
    }
}
