# Dumpster Gang 衣柜全装扮解锁器

**简体中文** | [English](README.en.md)

**版本：v1.0**　|　**平台：Windows（Steam）**　|　**已验证游戏 Build：27465015（游戏版本 1.0.2）**

一个小型、一次性的离线存档修改器。无需安装 Mod、UE4SS 或第三方修改器客户端，不修改游戏安装目录，也不向游戏进程注入代码。

## 下载

| 语言 | 文件 | 大小 |
| --- | --- | ---: |
| 简体中文 | [下载中文版 EXE](https://github.com/Rozen-a/DumpsterGang-Wardrobe-Unlocker/raw/refs/heads/main/dist/DG_WardrobeUnlock_Offline_CN.exe) | 25 KB |
| English | [Download English EXE](https://github.com/Rozen-a/DumpsterGang-Wardrobe-Unlocker/raw/refs/heads/main/dist/DG_WardrobeUnlock_Offline_EN.exe) | 26 KB |

两个版本均为 v1.0，功能相同，仅命令行提示语言不同。可在 [SHA256SUMS.txt](SHA256SUMS.txt) 核对文件完整性。

## 解锁范围

| 装扮类型 | 数量 |
| --- | ---: |
| 帽子 | 30 |
| 皮肤 / 毛色 | 13 |
| 体型 | 4 |
| 表情 | 16 |
| **合计** | **63** |

仅针对已验证版本的本地衣柜装扮，不修改任务进度、家具、货币或其他存档文件。

## 使用方法

1. 至少启动过一次 Steam 正式版游戏，生成本地玩家存档。
2. **完全退出游戏**。
3. 双击下载的 EXE，无需放入游戏安装目录。
4. 程序自动识别本地玩家存档，显示当前与目标解锁数量；如存在多个玩家存档，请选择对应序号。
5. 输入 `Y` 并按回车确认。
6. 显示解锁成功后，正常启动游戏，打开衣柜检查。使用完可直接删除 EXE。

已全部解锁时，程序会直接提示无需修改。检测到不兼容的存档格式、游戏正在运行或文件异常时会停止操作。

## 存档及备份

- 修改对象：`%LOCALAPPDATA%\RaccoonGame\Saved\SaveGames\<SteamID>\CosmeticsData_i.sav`
- 若存在原衣柜存档，修改前会通过文件替换机制保存备份至 `%LOCALAPPDATA%\RaccoonGame\Saved\WardrobeUnlockBackups\`。
- 若没有衣柜存档，工具会为对应正式版玩家配置创建该存档；不会更改其他文件。
- 工具离线运行，不访问网络、不上传存档或收集个人数据。
- 如需还原，先退出游戏，再将对应的备份文件恢复为原玩家目录中的 `CosmeticsData_i.sav`。建议保留当前文件的副本。云存档或游戏备用存档可能影响恢复，检查游戏内结果。

## 已完成验证

- 原版游戏真实测试：将衣柜恢复到初始 6 项，在未安装 Mod 和 UE4SS 的情况下通过独立 EXE 重新解锁，游戏内确认成功。
- 生成的 63 项存档与游戏自身生成的全解锁存档 SHA-256 一致。
- 通过部分装扮合并、保留原有数据、重复运行、异常存档拒绝等自检。中英文 v1.0 均通过自检。

其他平台、游戏更新后的版本尚未验证。

## 项目结构

```text
DumpsterGang-Wardrobe-Unlocker/
├── README.md                          # 中文使用说明
├── README.en.md                       # 英文使用说明
├── LICENSE                            # MIT 许可证
├── .gitignore                         # Git 忽略规则
├── SHA256SUMS.txt                      # 发布文件校验值
├── build.cmd                          # 编译与自检脚本
├── dist/                              # v1.0 可执行文件
│   ├── DG_WardrobeUnlock_Offline_CN.exe # 中文版
│   └── DG_WardrobeUnlock_Offline_EN.exe # 英文版
└── src/                               # C# 源码
    ├── en/
    │   └── WardrobeUnlock.cs           # 英文版源码
    └── zh-CN/
        └── WardrobeUnlock.cs           # 中文版源码
```

## 源码与编译

使用 C# 和 Windows .NET Framework。源码位于 [src/en](src/en) 与 [src/zh-CN](src/zh-CN)。可在带有 .NET Framework C# 编译器的 Windows 上运行 `build.cmd`，生成文件位于 `build/`，并执行只读自检。

## 声明

本项目是非官方的个人本地存档工具，与游戏开发商或发行商无关联。使用前请了解游戏相关规则并备份自己的存档。游戏名称、装扮标识及格式信息仅作兼容性用途；游戏本身及其资产仍归相应权利人所有。本工具源码按 [MIT 许可证](LICENSE) 提供，无任何保证。
