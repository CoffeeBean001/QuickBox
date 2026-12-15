using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Imaging;
using QuickBox.Services;

namespace QuickBox
{
    public partial class App : Application
    {
        private Mutex? _mutex;
        private EventWaitHandle? _activateEvent;
        private System.Windows.Forms.NotifyIcon? _tray;
        private MainWindow? _window;
        private volatile bool _shuttingDown;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (e.Args.Length >= 2 && e.Args[0] == "--icontest")
            {
                RunIconTest(e.Args[1]);
                Shutdown();
                return;
            }

            AppPaths.MigrateLegacyData();
            AppPaths.EnsureDirs();
            DispatcherUnhandledException += (_, args) =>
            {
                AppPaths.Log("未处理异常: " + args.Exception);
                args.Handled = true;
            };

            _mutex = new Mutex(true, "QuickBox.SingleInstance.9F2C", out var createdNew);
            if (!createdNew)
            {
                try { EventWaitHandle.OpenExisting("QuickBox.Activate.9F2C").Set(); } catch { }
                Shutdown();
                return;
            }

            _activateEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "QuickBox.Activate.9F2C");
            var thread = new Thread(ActivateLoop) { IsBackground = true, Name = "QuickBox.Activate" };
            thread.Start();

            var data = Store.Load();
            _window = new MainWindow(data);
            MainWindow = _window;
            AutoStart.SyncToCurrentExe();
            CreateTray();

            var autoStart = e.Args.Any(a => string.Equals(a, "--autostart", StringComparison.OrdinalIgnoreCase));
            if (!autoStart)
                _window.ShowFirstTime();
        }

        private void ActivateLoop()
        {
            while (!_shuttingDown)
            {
                try
                {
                    if (_activateEvent == null || !_activateEvent.WaitOne(500)) continue;
                    if (_shuttingDown) return;
                    Dispatcher.BeginInvoke(new Action(() => _window?.ShowFromBackground()));
                }
                catch { return; }
            }
        }

        private void CreateTray()
        {
            try
            {
                var iconPath = Path.Combine(AppPaths.AppRoot, "app.ico");
                var icon = File.Exists(iconPath)
                    ? new System.Drawing.Icon(iconPath)
                    : System.Drawing.SystemIcons.Application;

                _tray = new System.Windows.Forms.NotifyIcon
                {
                    Icon = icon,
                    Text = "快捷收纳盒 · Ctrl+M 唤醒",
                    Visible = true
                };
                _tray.MouseClick += (_, args) =>
                {
                    if (args.Button == System.Windows.Forms.MouseButtons.Left)
                        Dispatcher.BeginInvoke(new Action(() => _window?.Toggle()));
                    else if (args.Button == System.Windows.Forms.MouseButtons.Right)
                        Dispatcher.BeginInvoke(new Action(ShowTrayMenu));
                };
                _tray.DoubleClick += (_, _) =>
                    Dispatcher.BeginInvoke(new Action(() => _window?.ShowFromBackground()));
            }
            catch (Exception ex)
            {
                AppPaths.Log("托盘图标创建失败: " + ex.Message);
            }
        }

        private void ShowTrayMenu()
        {
            var menu = new ContextMenu();

            var show = new MenuItem { Header = "显示主界面", InputGestureText = "Ctrl+M" };
            show.Click += (_, _) => _window?.ShowFromBackground();

            var settings = new MenuItem { Header = "设置…" };
            settings.Click += (_, _) =>
            {
                _window?.ShowFromBackground();
                _window?.OpenSettings();
            };

            var exit = new MenuItem { Header = "退出" };
            exit.Click += (_, _) => ExitApp();

            menu.Items.Add(show);
            menu.Items.Add(settings);
            menu.Items.Add(new Separator());
            menu.Items.Add(exit);

            menu.Placement = PlacementMode.MousePoint;
            menu.IsOpen = true;
        }

        public void ExitApp()
        {
            _shuttingDown = true;
            try { _tray?.Dispose(); } catch { }
            _tray = null;
            _window?.AllowExit();
            _window?.Close();
            Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _shuttingDown = true;
            try { _tray?.Dispose(); } catch { }
            try { _activateEvent?.Dispose(); } catch { }
            try { _mutex?.ReleaseMutex(); } catch { }
            try { _mutex?.Dispose(); } catch { }
            base.OnExit(e);
        }

        /// <summary>图标提取自测：QuickBox.exe --icontest &lt;输出目录&gt;</summary>
        private static void RunIconTest(string outDir)
        {
            Directory.CreateDirectory(outDir);
            var samples = new (string label, string path)[]
            {
                ("notepad", Path.Combine(Environment.SystemDirectory, "notepad.exe")),
                ("cmd", Path.Combine(Environment.SystemDirectory, "cmd.exe")),
                ("mspaint", Path.Combine(Environment.SystemDirectory, "mspaint.exe")),
                ("calc", Path.Combine(Environment.SystemDirectory, "calc.exe")),
                ("explorer", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe")),
                ("windows", Environment.GetFolderPath(Environment.SpecialFolder.Windows)),
                ("desktop", Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)),
                ("hosts", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                    @"System32\drivers\etc\hosts")),
            };

            foreach (var (label, path) in samples)
            {
                var img = ShellIcon.Get(path, 256);
                if (img == null)
                {
                    AppPaths.Log("图标自测失败: " + label + " " + path);
                    continue;
                }
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(img));
                using var fs = File.Create(Path.Combine(outDir, label + ".png"));
                encoder.Save(fs);
            }
        }
    }
}
