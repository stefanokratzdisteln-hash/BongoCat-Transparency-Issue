# Signing Bongo Cat Hover v2.4

[English](#signing-bongo-cat-hover-v23) · [简体中文](#签署-bongo-cat-hover-v23)

The signed workflow is reserved for the separate `v2.4-signed` tag. Approval and both signatures are required.

签名工作流仅用于独立的 `v2.4-signed` 标签，必须先获批并通过双签名验证。

**Before approval**, keep the repository variable `SIGNPATH_APPROVED` set to `false`. Pushes to `main`, pull requests and manual `test` runs use Windows runners without signing credentials. They never publish binaries. Follow the [Code signing policy](../../CODE_SIGNING.md) and [Foundation terms](https://signpath.org/terms).

## After SignPath accepts the project

1. Enable multi-factor authentication on GitHub and SignPath. In the approved SignPath organization link the GitHub.com trusted build system to **Bongo Cat Hover**. Authorize the [SignPath GitHub App](https://github.com/apps/signpath) for this repository only as required by the [GitHub integration](https://docs.signpath.io/trusted-build-systems/github).
2. Configure the two artifact configurations with slugs `launcher` and `installer` using [launcher.xml](./launcher.xml) and [installer.xml](./installer.xml). Each accepts a GitHub artifact ZIP with a specific executable, product and version. Use production signing with manual approval. Restrict signing to this repository, `main` and `.github/workflows/windows.yml` in SignPath, with Foundation support if required.
3. In GitHub **Settings → Environments → signpath-production**, keep the deployment branch restricted to `main`. Add the three environment variables below from the approved project. Store a submitter-only token as an **environment secret**. Never send tokens in chat, commits or logs.
4. Only once approval and setup are complete, set the **repository variable** `SIGNPATH_APPROVED` to `true` under **Settings → Secrets and variables → Actions → Variables**. This flag alone cannot sign or publish anything.

| Name | Scope | Value |
| --- | --- | --- |
| `SIGNPATH_ORGANIZATION_ID` | Environment variable | SignPath organization ID |
| `SIGNPATH_PROJECT_SLUG` | Environment variable | Approved project slug |
| `SIGNPATH_SIGNING_POLICY_SLUG` | Environment variable | Production policy slug |
| `SIGNPATH_API_TOKEN` | Environment secret | Submitter token without approval rights |

## Sign and publish

1. Review the latest commit and its tests. From [Windows build and signed release](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml), the repository owner selects **Run workflow → main → sign-and-publish-v2.4**.
2. Check the repository, commit, build and file for each request in SignPath. Approve the launcher first. The workflow verifies the signature, embeds the exact file and submits the installer for separate approval. Each request waits up to 60 minutes.
3. Two jobs check the SignPath Foundation publisher, trusted timestamped Windows signatures, product name, version `2.4.0.0` and the exact embedded launcher bytes. The publication job checks the uploaded installer and `SHA256SUMS.txt` against their GitHub asset digests before creating the new tag and publishing. v1 and v2 are preserved.
4. Verify the public download and both hashes in the release notes. Set `SIGNPATH_APPROVED` back to `false`. Update both project home pages and the policy to reflect the confirmed release.

If a job fails, inspect the log, pending signing requests, drafts and tags. Resolve the cause before retrying. Never bypass the verification step, substitute a test signature or move an existing release tag.

---

# 签署 Bongo Cat Hover v2.4

**获批前**，保持仓库变量 `SIGNPATH_APPROVED` 为 `false`。向 `main` 推送、创建拉取请求或手动运行 `test` 只会在 Windows 上构建和测试，不使用签名凭据，也不发布文件。请遵守[代码签名政策](../../CODE_SIGNING.md)和[基金会条款](https://signpath.org/terms)。

## 项目获批后

1. 在 GitHub 和 SignPath 开启多因素认证。在获批的 SignPath 组织中，将 GitHub.com 可信构建系统关联到 **Bongo Cat Hover**。按 [GitHub 集成说明](https://docs.signpath.io/trusted-build-systems/github)授权 [SignPath GitHub 应用](https://github.com/apps/signpath)，仅选择本仓库。
2. 用 [launcher.xml](./launcher.xml) 和 [installer.xml](./installer.xml) 配置两个签名对象，标识符分别为 `launcher` 和 `installer`。两者均限定 GitHub 构建产物 ZIP 内的文件名、产品名和版本。在生产签名策略中启用人工审批，限制来源为本仓库的 `main` 分支及 `.github/workflows/windows.yml`。如需由基金会配置，请联系审核人员。
3. 在 GitHub **Settings → Environments → signpath-production** 中保留仅限 `main` 的分支限制。填入下表中的三个环境变量。将仅可提交请求的令牌保存为**环境机密**，请勿将令牌发到聊天、提交记录或日志。
4. 确认获批并完成配置后，在 **Settings → Secrets and variables → Actions → Variables** 将**仓库变量** `SIGNPATH_APPROVED` 改为 `true`。仅修改此变量不会启动签名或发布。

| 名称 | 范围 | 内容 |
| --- | --- | --- |
| `SIGNPATH_ORGANIZATION_ID` | 环境变量 | SignPath 组织 ID |
| `SIGNPATH_PROJECT_SLUG` | 环境变量 | 已获批的项目标识符 |
| `SIGNPATH_SIGNING_POLICY_SLUG` | 环境变量 | 生产签名策略标识符 |
| `SIGNPATH_API_TOKEN` | 环境机密 | 无审批权限的提交者令牌 |

## 签名与发布

1. 检查最新提交和测试结果。仓库所有者在[工作流页面](https://github.com/stefanokratzdisteln-hash/BongoCat-Transparency-Issue/actions/workflows/windows.yml)选择 **Run workflow → main → sign-and-publish-v2.4**。
2. 逐项核对 SignPath 请求中的仓库、提交、构建和文件。先审批启动器。工作流验证签名，将同一个文件嵌入安装包，然后单独提交安装包供审批。每次最多等待 60 分钟。
3. 签名与发布两个作业都会检查发布者 SignPath Foundation、带时间戳且可信的 Windows 签名、产品名、版本 `2.4.0.0` 以及内嵌启动器的完整内容。发布作业还会核对 GitHub 上安装包和 `SHA256SUMS.txt` 的摘要，然后创建新标签并发布。原 v1 和 v2 均保留。
4. 核实公开下载和发布说明中的两项校验值。将 `SIGNPATH_APPROVED` 改回 `false`，并同步更新双语项目首页和签名政策。

作业失败时，请核查日志、待审批的签名请求、草稿和标签。解决原因后再重试。请勿跳过验证、使用测试签名替代正式签名或移动已有发布标签。
