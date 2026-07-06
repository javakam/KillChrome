# KillChrome

KillChrome 是一个 Windows 托盘小工具，用来管理豆包浏览器。

它的核心用途很简单：启动豆包浏览器，或者直接结束豆包浏览器进程，让豆包下次启动时走自己的崩溃恢复机制。

## 功能

- 显示豆包浏览器当前状态和进程数。
- 启动豆包浏览器。
- 崩溃豆包浏览器，也就是结束所有 `Doubao.exe` 进程。
- 关闭主窗口后收起到系统托盘。
- 双击托盘图标显示主界面。
- 托盘右键菜单支持显示主界面、启动、崩溃、关于和退出。
- 单实例运行，重复启动只会唤起已有窗口。

## 注意

`崩溃豆包浏览器` 会直接结束进程。未保存的网页输入、上传、下载、付款流程、正在填写的表单都可能丢失。

建议只在你明确想保留当前标签页，并准备下次启动时点击豆包自己的恢复按钮时使用。

## 运行

直接运行：

```powershell
dist\KillChrome.exe
```

## 编译

本项目使用 Windows 自带的 .NET Framework C# 编译器，不依赖 `dotnet` SDK。

编译测试：

```powershell
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe' /nologo /target:exe /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:tests\KillChrome.Core.Tests\KillChrome.Core.Tests.exe src\KillChrome.Core\*.cs src\KillChrome.App\AppText.cs src\KillChrome.App\AppIcon.cs src\KillChrome.App\AboutForm.cs src\KillChrome.App\MainForm.cs src\KillChrome.App\SingleInstanceGuard.cs tests\KillChrome.Core.Tests\Program.cs
& .\tests\KillChrome.Core.Tests\KillChrome.Core.Tests.exe
```

编译程序：

```powershell
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe' /nologo /target:winexe /platform:anycpu /win32icon:src\KillChrome.App\KillChrome.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:dist\KillChrome.exe src\KillChrome.Core\*.cs src\KillChrome.App\*.cs
```

## 作者

- 作者：javakam
- GitHub：https://github.com/javakam
