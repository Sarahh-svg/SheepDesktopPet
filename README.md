# 懒羊羊桌宠 · 互动轮换版

Windows 透明桌宠，使用 C#、Windows Forms 和 GDI+ 编写。默认同时开启自动轮换和智能触发。互动时暂停当前动作，结束后从原进度继续。

![站姿、表情和互动演示](docs/preview.gif)

<a href="https://github.com/Sarahh-svg/SheepDesktopPet/releases/latest/download/SheepDesktopPet-Windows.zip"><img src="./download-windows.png" alt="直接下载 Windows 版（ZIP）" width="232"></a>

## 运行

如果下载的是 Windows 成品包，解压后双击 `SheepDesktopPet.exe`。图片已经嵌入程序，可单独运行。右键点击桌宠可调整大小、切换模式、设置置顶或退出。

## 从源码构建

在安装了 .NET Framework 4.x 及其 C# 编译器的 Windows 电脑上，解压项目后双击根目录的 `build.bat`。也可以在项目根目录打开 PowerShell 执行以下命令。

```powershell
.\build.bat
.\bin\SheepDesktopPet.exe
```

编译脚本使用系统的 `csc.exe`，无需下载 NuGet 包。重新编译前请退出正在运行的同路径程序。

## 互动方式

| 操作或条件 | 桌宠反应 |
| --- | --- |
| 平时 | 站立、吃菜叶、摇椅睡觉、侧躺小睡，循环播放 |
| 鼠标靠近 | 好奇地看向鼠标 |
| 单击 | 投喂菜叶 |
| 双击 | 眯眼大笑并跳两下 |
| 按住左键拖动 | 皱眉嘟嘴并跟随拖动 |
| 白天闲置三分钟 | 在摇椅上睡觉，恢复操作后继续轮换 |
| 当地时间 12 点和 18 点整的第一分钟 | 程序运行且电脑未闲置时自动进食一次 |
| 当地时间 23 点到次日 7 点 | 侧躺睡觉 |

程序通过 Windows 的最近输入时间判断闲置，不读取按键内容。预览展示连续触发的效果，未按真实闲置时间等待。

## 开发与测试

- `src/Program.cs` 包含窗口、动画、交互逻辑和内置测试。
- `assets/` 保存站姿及动作帧图。修改图片时请保留文件名和帧布局。
- `docs/preview.gif` 用于本页动态预览。

构建后可运行内置测试。退出码为 0 表示通过。

```powershell
$p = Start-Process .\bin\SheepDesktopPet.exe -ArgumentList test -Wait -PassThru
$p.ExitCode
```

## 素材说明

这是非官方个人项目。角色和动画素材的来源见 [素材清单](ASSETS.md)。本仓库未附带第三方角色或动画的再分发授权，也未指定开源许可证。
