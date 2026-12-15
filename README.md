# QuickBox · 快捷收纳盒

> 把常用的 **软件 / 文件夹 / 文件** 收进一个小窗口：`Ctrl + M` 唤出，双击打开，再按 `Ctrl + M` 收回。

一个 Windows 桌面小工具，用 C# + WPF（.NET 10）写成，不依赖任何第三方库。

![界面预览](docs/preview.png)

---

## 特性

| 功能 | 说明 |
| --- | --- |
| 全局热键 | `Ctrl + M` 唤出 / 隐藏，任何程序里都生效；热键被占用时会在窗口底部提示 |
| 收纳应用、文件夹、文件 | 右上角「添加」可分类型多选，也支持把文件 / 文件夹直接拖进窗口 |
| 双击打开 | 双击卡片即打开；文件夹在资源管理器打开，文件用默认程序打开 |
| 图标库 | 内置 500 个免费图标（Bootstrap Icons，MIT），放在 `Run\icons\`，可自由增删 |
| 图标自定义 | 右键「更换图标…」从图标库挑选，或「从文件提取图标…」从任意 exe / dll / ico 取图标 |
| 开机自启 | 设置里勾选，写入 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`，无需管理员权限 |
| 其他 | 搜索过滤、失焦自动隐藏、托盘常驻、单实例、窗口位置记忆、拖拽排序 |

## 快捷键

| 按键 | 作用 |
| --- | --- |
| `Ctrl + M` | 唤出 / 隐藏主界面（全局） |
| `Esc` | 隐藏主界面 |
| `Ctrl + F` | 聚焦搜索框 |
| `Enter` | 打开当前选中项 |
| `↑` / `↓` | 在项目间移动 |

## 快速开始

环境要求：**Windows 10 / 11** + **.NET 10 SDK**（[下载](https://dotnet.microsoft.com/download)）。

```text
双击 Start.bat   # 首次会自动编译，之后秒开
双击 Build.bat   # 改过代码后重新编译（会先关掉正在运行的实例）
```

也可以手动编译：

```bash
dotnet build App/QuickBox.csproj -c Release -o Run
```

> 两个 `.bat` 里的提示刻意只用 ASCII 字符：批处理由 cmd 按系统代码页解析，
> 混入中文在非中文系统或另存为 UTF-8 后容易解析错乱。

## 项目结构

```text
QuickBox/
├─ App/                    # 源码（WPF）
│  ├─ Models/              # 数据模型
│  ├─ Services/            # 热键、图标提取、开机自启、存储、内存回收
│  ├─ Views/               # 图标库 / 设置 / 输入框
│  ├─ Themes/              # 颜色与控件样式
│  ├─ icons/               # 图标库（500 个 PNG）
│  ├─ MainWindow.xaml(.cs) # 主界面
│  └─ QuickBox.csproj
├─ Run/                    # 编译产物：exe + 图标库 icons/（不入库）
├─ docs/preview.png        # 界面截图
├─ Start.bat               # 启动（缺 exe 时自动编译一次）
├─ Build.bat               # 重新编译
├─ USAGE.txt               # 详细使用说明
└─ LICENSE

%AppData%\QuickBox\         # 用户数据（不在仓库里）
├─ data.json               # 收纳列表与设置
├─ data.json.bak           # 上一次保存的备份
└─ data\icons\             # 自动提取 / 导入的图标
```

程序本体和图标库在 `Run\`；**你的收纳列表存在用户目录，不在程序目录里**，所以重新下载新版、换文件夹、开机都不会丢：

- `%AppData%\QuickBox\data.json` —— 收纳列表与设置（每次保存自动留一份 `data.json.bak`）
- `%AppData%\QuickBox\data\icons\` —— 自动提取 / 导入的图标
- `Run\icons\` —— 图标库（500 个预置图标，可自由增删）

换电脑想带走列表：把 `%AppData%\QuickBox` 整个文件夹拷过去即可。
旧版本把 `data.json` 放在 exe 旁边，首次启动会自动迁移到 `%AppData%\QuickBox`。

## 实现要点

- **全局热键**：`RegisterHotKey`（`MOD_CONTROL | MOD_NOREPEAT` + `VK_M`），窗口隐藏时依然有效。
- **图标提取**：`IShellItemImageFactory::GetImage` 取 256px 大图标（`HBITMAP` → `GetDIBits` → `Pbgra32`），比 `SHGetFileInfo` 的 32px 清楚得多。
- **无边框窗口也能拖动**：`AllowsTransparency` 的分层窗口里，Alpha=0 的像素不接收鼠标，所以窗口底色用 Alpha=1 的近透明实色；拖拽统一走 `Services/DragHelper`，遇到按钮 / 列表项 / 输入框不接管。
- **图标即时刷新**：卡片图标属性实现 `INotifyPropertyChanged`，换图标后立刻重绘。
- **内存**：启动用 `dotnet build` 的框架依赖产物而不是压缩单文件（压缩包运行库会解压常驻，多占 70MB）；隐藏后用 `SetProcessWorkingSetSize(-1, -1)` 把闲置页面还给系统，常驻约 10MB。
- **数据不丢**：列表存 `%AppData%\QuickBox\data.json`（用户级，所有程序副本共用），每次保存先备份 `data.json.bak`、主文件损坏自动回退；启动时把开机自启注册表同步到当前运行的 exe，避免换了目录后开机启动到旧副本；旧版放在 exe 旁的 `data.json` 首次启动自动迁移。

## 图标来源

图标库来自 [Bootstrap Icons](https://github.com/twbs/icons) v1.11.3（MIT License），
渲染成深色渐变背景 + 白色字形的 160×160 PNG。可自由商用，也可替换成自己的图标。

## 许可证

[MIT](LICENSE) © 2026 CoffeeBean001

---

## English

**QuickBox** is a tiny Windows launcher for tucking away your frequently used apps, folders and files.
Press `Ctrl + M` to summon it, double-click a tile to open it, press `Ctrl + M` again to hide.

- Global hotkey (`Ctrl + M`), tray resident, optional run-at-login
- Add applications / folders / files by picker or drag & drop
- 500 bundled icons, plus icon replacement or extraction from any exe / dll / ico
- Fuzzy search, auto-hide on focus loss, drag to reorder

**Requirements:** Windows 10/11 + .NET 10 SDK. Double-click `Start.bat` (builds on first run), or run
`dotnet build App/QuickBox.csproj -c Release -o Run`.

Licensed under the MIT License. Icons by [Bootstrap Icons](https://github.com/twbs/icons) (MIT).
