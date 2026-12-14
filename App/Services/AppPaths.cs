using System;
using System.IO;

namespace QuickBox.Services
{
    /// <summary>程序使用的目录约定：图标库、数据、配置文件都在 exe 同级目录，方便整体拷走。</summary>
    public static class AppPaths
    {
        public static string Root { get; }

        /// <summary>图标库（用户可自行往里丢 png / jpg / ico）</summary>
        public static string IconsDir => Path.Combine(Root, "icons");

        /// <summary>程序自动生成的数据（提取出来的图标等）</summary>
        public static string DataDir => Path.Combine(Root, "data");

        public static string GeneratedIconsDir => Path.Combine(DataDir, "icons");

        public static string DataFile => Path.Combine(Root, "data.json");

        public static string LogFile => Path.Combine(DataDir, "error.log");

        public static string ExePath => Environment.ProcessPath ?? Path.Combine(Root, "QuickBox.exe");

        static AppPaths()
        {
            Root = ResolveRoot();
        }

        private static string ResolveRoot()
        {
            var dir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            if (string.IsNullOrEmpty(dir)) dir = Environment.CurrentDirectory;
            if (IsWritable(dir)) return dir;

            var alt = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QuickBox");
            Directory.CreateDirectory(alt);
            return alt;
        }

        private static bool IsWritable(string dir)
        {
            try
            {
                var probe = Path.Combine(dir, ".qb_write_probe");
                File.WriteAllText(probe, "1");
                File.Delete(probe);
                return true;
            }
            catch { return false; }
        }

        public static void EnsureDirs()
        {
            try
            {
                Directory.CreateDirectory(IconsDir);
                Directory.CreateDirectory(DataDir);
                Directory.CreateDirectory(GeneratedIconsDir);
            }
            catch { /* 忽略：只影响图标写入 */ }
        }

        public static string Resolve(string? relativeOrAbsolute)
        {
            if (string.IsNullOrWhiteSpace(relativeOrAbsolute)) return string.Empty;
            return Path.IsPathRooted(relativeOrAbsolute)
                ? relativeOrAbsolute
                : Path.Combine(Root, relativeOrAbsolute.Replace('/', Path.DirectorySeparatorChar));
        }

        /// <summary>转成相对 Root 的路径（用于存储），跨盘/外部路径保持绝对。</summary>
        public static string ToStoredPath(string absolute)
        {
            try
            {
                var rel = Path.GetRelativePath(Root, absolute);
                if (!rel.StartsWith("..") && !Path.IsPathRooted(rel))
                    return rel.Replace('\\', '/');
            }
            catch { }
            return absolute;
        }

        public static void Log(string message)
        {
            try
            {
                Directory.CreateDirectory(DataDir);
                File.AppendAllText(LogFile,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            }
            catch { }
        }
    }
}
