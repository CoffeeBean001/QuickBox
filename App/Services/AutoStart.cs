using System;
using Microsoft.Win32;

namespace QuickBox.Services
{
    /// <summary>开机自启（写 HKCU\...\Run，无需管理员权限）。</summary>
    public static class AutoStart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "QuickBox";

        public static bool IsEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
                var value = key?.GetValue(ValueName) as string;
                return !string.IsNullOrWhiteSpace(value);
            }
            catch { return false; }
        }

        /// <summary>
        /// 开机自启已开启时，把注册表里的路径改成当前这份 exe。
        /// 下载了新版本 / 把文件夹改名或挪走后，开机启动的就还是你最近在用的这一份。
        /// </summary>
        public static void SyncToCurrentExe()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
                if (key == null) return;
                var value = key.GetValue(ValueName) as string;
                if (string.IsNullOrWhiteSpace(value)) return;

                var expected = "\"" + AppPaths.ExePath + "\" --autostart";
                if (!string.Equals(value, expected, StringComparison.OrdinalIgnoreCase))
                    key.SetValue(ValueName, expected, RegistryValueKind.String);
            }
            catch (Exception ex)
            {
                AppPaths.Log("同步开机启动路径失败: " + ex.Message);
            }
        }

        public static bool SetEnabled(bool enabled)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
                if (key == null) return false;

                if (enabled)
                    key.SetValue(ValueName, "\"" + AppPaths.ExePath + "\" --autostart", RegistryValueKind.String);
                else if (key.GetValue(ValueName) != null)
                    key.DeleteValue(ValueName, false);

                return true;
            }
            catch (Exception ex)
            {
                AppPaths.Log("设置开机启动失败: " + ex.Message);
                return false;
            }
        }
    }
}
