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
