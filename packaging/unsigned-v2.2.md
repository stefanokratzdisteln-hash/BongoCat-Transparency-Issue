## Windows x64

The GitHub installer is **unsigned**. Windows may display “Unknown publisher”. Verify the installer against `SHA256SUMS.txt` before running it. The [Microsoft Store edition](https://apps.microsoft.com/detail/9N4TP2MHV8LW) is distributed separately. Check its version for sign-in support.

1. Install or repair v2.2. Use **Windows sign-in… → Enable** in the installer to opt in. Keep Steam set to start with Windows.
2. If Windows requires elevation (740), open the installed **BongoCat.exe → Properties → Compatibility** and clear **Run this program as an administrator**. Keep Windows User Account Control enabled.
3. Use **Windows sign-in… → Remove shortcut** to stop sign-in launch. Keep just one startup method.

The launcher waits up to two minutes, checks the local game files, starts Bongo Cat when ready, then exits. It never retries with administrator rights. No Steam Cloud settings change. [Installation and restoration](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/v2.2/README.md)

## 简体中文

GitHub 安装包**未签名**，Windows 可能显示“未知发布者”。运行前请核对 `SHA256SUMS.txt`。[微软商店版](https://apps.microsoft.com/detail/9N4TP2MHV8LW) 单独分发，登录启动功能请以实际商店版本为准。

1. 安装或修复 v2.2，选择“Windows 登录启动… → 启用”。请让 Steam 随 Windows 启动。
2. 若出现错误 740，请打开游戏本体 BongoCat.exe 的“属性 → 兼容性”，取消勾选“以管理员身份运行此程序”。保留系统用户账户控制。
3. 选择“Windows 登录启动… → 移除登录快捷方式”即可停止登录启动。只需保留一种启动方式。

工具最多等待两分钟，检查本地游戏文件，就绪后启动猫咪并退出。不会请求提权重试，也不会改动 Steam 云同步设置。[安装与还原说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/v2.2/README.zh-CN.md)
