# KSP RSS Colony Patches / RSS 殖民地补丁集

Main branch additions / 主分支新增：Balance 电推 6× thrust, 2× Isp (flight test pending). Compatibility/GameData/JebJebGo/KaribouSearch.cfg enables Karibou editor search. Earlier ZIPs omit these files.
## English

34 optional ModuleManager patches for a KSP 1.12.5 Real Solar System installation. Install only the groups or individual files you need. Merge each selected GameData folder into KSP, preserving the ZZZ_ColonyCN_Patches path and filenames for patch order. The original mods and ModuleManager must be installed separately. Back up saves and designs before changing balance, resource or parachute configurations.

| Pack | Files | Scope |
| --- | ---: | --- |
| [Localization](Localization/GameData/ZZZ_ColonyCN_Patches) | 15 | Simplified Chinese strings for MKS, USI-LS, Artemis, KRE, kOS, KAC and more |
| [Balance](Balance/GameData/ZZZ_ColonyCN_Patches) | 7 | RSS/SMURFF tuning, engine Isp, SuperDraco, Orion service modules and crew supplies |
| [Tanks](Tanks/GameData/ZZZ_ColonyCN_Patches) | 4 | B9 fuel options, US2 mass groups and electric cooling for eligible cryogenic tanks |
| [Compatibility](Compatibility/GameData) | 8 | Karibou wheels and ground tether, rover contracts, US2 science, RealChute conversion, optional docking port hiding and EVA scrap protection |

These are settings for a particular mod stack. Review each file's target selectors and dependencies before installing. The wheel patch credits [MKS PR 1573](https://github.com/UmbraSpaceIndustries/MKS/pull/1573). No upstream mod binaries are included.

## 简体中文

四组补丁可分别下载。只需翻译时装 Localization。将所需 GameData 合并到游戏目录，保留目录名和文件名。安装前备份存档及设计，在独立存档检查 ModuleManager 日志。按需选择具体文件。

- Localization 含 MKS、USI-LS、猎户座、航天飞机、闹钟等汉化。MKS 插件内部的面板翻译另见下方工具。
- Balance 改发动机比冲、服务舱散热及补给等数值。它会影响既有载具性能。
- Tanks 针对 B9PartSwitch、CryoTanks、SMURFF 和相关扩展。部分配置依赖 Near Future Construction 与 Far Future Technologies。常规低温罐可改为直接耗电冷却。移除前先将设计和在飞载具恢复为原有罐型。
- Compatibility 含车轮、轮舱地面固定、合同、科学仪器和降落伞适配，也含隐藏部分对接口及关闭通用 EVA 拆解的可选设置。专用拆除工具仍然有效。

## MKS UI translation tool / MKS 面板汉化工具

Optional source tool for Windows, .NET 8 SDK and Mono.Cecil 0.11.4. Run from the extracted MKS-UI directory with your own unmodified DLLs. Only the two exact SHA-256 baselines in Build-Translation.ps1 are accepted. The script writes to temporary storage. It does not change GameData.

    .\Build-Translation.ps1 -Game 'D:\Games\KSP' -CecilPath 'D:\Tools\Mono.Cecil.dll'

此工具包单独解压，在 MKS-UI 目录运行上方命令。使用 .NET 8 SDK 和 Mono.Cecil 0.11.4。若版本不符请停止。脚本只生成文件。退出游戏，备份原件后，将输出 stage 中的 KolonyTools.dll 和 USITools.dll 分别复制到 GameData/UmbraSpaceIndustries/MKS 和 GameData/000_USITools。回退时恢复两份原件。

## Localization v1.0.2 / 汉化更新

Standardizes the Chinese labels for Supplies, ColonySupplies, Mulch and Fertilizer across USI-LS parts, MKS descriptions, WOLF recipes and the UI glossary. Resource IDs and gameplay values are unchanged.

统一使用生活补给（Supplies）、殖民地物资（ColonySupplies）、有机废料（Mulch）和肥料（Fertilizer）。已安装旧版界面汉化的玩家只需覆盖汉化包，无需重新生成 DLL。

## Karibou ground tether / 轮舱地面固定

The optional ZZZZZZ_Karibou_WheelBay_Tether.cfg adds the USITools ground tether switch to KER_WheelBay. Only install this file if you only need the switch. The tether affects the whole connected vessel. Release it before moving. Deploying struts and activating the tether are separate actions.

仅需此功能时只安装 ZZZZZZ_Karibou_WheelBay_Tether.cfg。落地停稳后右键 Karibou 重型车轮储物舱查看地面固定状态。支脚展开和地面固定分开操作。开关作用于整艘连接载具，移动前先解除固定。

## Downloads / 下载

| ZIP | SHA-256 |
| --- | --- |
| [Localization](https://github.com/starmatch666-droid/KSP-RSS-Colony-Patches/releases/download/v1.0.2/Localization-v1.0.2.zip) | `de2d6b263c57f7685ed5bea13e010f7b107af4aa0a7fee4184e56410c2642ed1` |
| [Balance](https://github.com/starmatch666-droid/KSP-RSS-Colony-Patches/releases/download/v1.0.0/Balance-v1.0.0.zip) | `22fed5987a5e22f53f4ef3a5962ad672668b047254147294aaf9d14ae4973c83` |
| [Tanks](https://github.com/starmatch666-droid/KSP-RSS-Colony-Patches/releases/download/v1.0.0/Tanks-v1.0.0.zip) | `1b03653ac61504da6c7025a5bfc4f07e77c44e40fd8aa0f3ce773873169fe3b9` |
| [Compatibility](https://github.com/starmatch666-droid/KSP-RSS-Colony-Patches/releases/download/v1.0.3/Compatibility-v1.0.3.zip) | `a52d7c27536d34e2ccaea57fdc72ebc514a0409c786ce9fe2c9525530d82d838` |
| [MKS-UI-Tool](https://github.com/starmatch666-droid/KSP-RSS-Colony-Patches/releases/download/v1.0.2/MKS-UI-Tool-v1.0.2.zip) | `2dab904b41303f7f801cd127574f9d74a8ff03c07eff79c8b5e4871d15ca674d` |

## License / 许可

[STARM-NC-1.0](LICENSE)

Only original code, configuration and documentation by starmatch666-droid are covered. Third-party material, including upstream text, assets and dependencies, remains subject to its original terms. Localization/ and Compatibility/GameData/ZZZ_ColonyCN_Patches/Karibou_Wheel_Fix.cfg (MKS PR #1573) are excluded.

仅适用于本项目作者的原创代码、配置和文档。第三方内容沿用原许可。汉化目录和引用 MKS PR #1573 的车轮补丁不在本授权范围内。

### Noncommercial use / 非商业使用

[STARM-NC-1.0](LICENSE) applies only to the author’s original contributions. Free sharing and modifications require attribution. Free public videos and streams may earn platform ad revenue. Other commercial use requires written permission. Anthropic is excluded. Third-party terms remain in effect.

仅限作者原创部分。允许署名后免费转载和修改，免费公开的实况、展示、评测和教程可获得平台广告分成。其他商用须另获书面许可。禁止 Anthropic 使用。第三方内容沿用原授权。
