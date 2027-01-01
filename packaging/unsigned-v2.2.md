<p>
  <a href="https://apps.microsoft.com/detail/9N4TP2MHV8LW">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/en-us%20light.svg">
      <img src="https://get.microsoft.com/images/en-us%20dark.svg" alt="Get Hover Transparency Helper from the Microsoft Store" width="161" height="44">
    </picture>
  </a>
  <a href="https://apps.microsoft.com/detail/9N4TP2MHV8LW">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="https://get.microsoft.com/images/zh-cn%20light.svg">
      <img src="https://get.microsoft.com/images/zh-cn%20dark.svg" alt="从微软商店获取 Hover Transparency Helper" width="161" height="44">
    </picture>
  </a>
</p>

**[Get Hover Transparency Helper v2.2 from the Microsoft Store](https://apps.microsoft.com/detail/9N4TP2MHV8LW) (recommended)**

v2.2 (`2.2.0.0`) is now available on the Microsoft Store for Windows x64. The Store signs the package and delivers updates. You’ll need Steam and Bongo Cat installed separately.

### Start Bongo Cat at Windows sign-in

Automatic launch is **off by default**. To use it, set Steam to start with Windows and disable any older Bongo Cat startup entry. Enable it in only one edition.

- **Microsoft Store (recommended)** — In the app, choose **Windows sign-in → Enable at sign-in**. To turn it off, choose **Disable at sign-in**.
- **GitHub installer** — Install or repair v2.2, then choose **Windows sign-in… → Enable** in the installer. To turn it off, choose **Windows sign-in… → Remove shortcut**.

At sign-in, the helper waits up to two minutes for Steam to start and game updates to finish. It then checks hover transparency, repairs it if needed, launches Bongo Cat and exits. If the wait times out, it skips this launch. It leaves Steam Cloud settings unchanged.

**Error 740?** Open **BongoCat.exe → Properties → Compatibility** and clear **Run this program as an administrator**. Keep Windows User Account Control enabled. The helper never retries with administrator rights.

**The GitHub installer below is unsigned.** Windows may show “Unknown publisher”. Before running the EXE, compare its SHA-256 with `SHA256SUMS.txt` from this release.

[Installation and restoration](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/main/README.md) · [Original v2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [v1 source](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1)

## 简体中文

**[从微软商店安装 Hover Transparency Helper v2.2](https://apps.microsoft.com/detail/9N4TP2MHV8LW)（推荐）**

v2.2（`2.2.0.0`）已正式上架微软商店，适用于 Windows x64。商店负责签名和提供更新。请另行安装 Steam 和 Bongo Cat。

### 登录 Windows 后自动启动 Bongo Cat

此功能**默认关闭**。如需使用，请先让 Steam 随 Windows 启动，停用旧的 Bongo Cat 启动项。只需在一个版本中开启登录启动。

- **微软商店版（推荐）** — 在应用中选择 **登录启动 → 启用登录启动**。如需关闭，选择 **停用登录启动**。
- **GitHub 独立安装包** — 安装或修复 v2.2 后，在安装器中选择 **Windows 登录启动… → 启用**。如需关闭，选择 **Windows 登录启动… → 移除登录快捷方式**。

登录后，工具会等待 Steam 启动和游戏更新完成，最多两分钟。就绪后检查悬停半透明设置，按需修复，启动 Bongo Cat 后退出。若超时则跳过本次启动。工具不会更改 Steam 云同步设置。

**遇到错误 740？** 打开 **BongoCat.exe → 属性 → 兼容性**，取消勾选 **以管理员身份运行此程序**。请保持 Windows 用户账户控制开启。工具不会以管理员权限重试。

**下方的 GitHub 安装包未签名。** Windows 可能显示“未知发布者”。运行前请将 EXE 的 SHA-256 校验值与本次发布的 `SHA256SUMS.txt` 进行比对。

[安装与还原说明](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/blob/main/README.zh-CN.md) · [原版 v2](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/releases/tag/v2) · [v1 源码](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/tree/v1)
