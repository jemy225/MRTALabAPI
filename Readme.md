<h1 align="center">MRT&amp;Lab API</h1>

<p align="center">
  <img src="./figs/yulogo.png" width="80" alt="MRT&A Lab">
  <img src="./figs/logo.png" width="75" alt="MRT&A Lab">
</p>

<h3 align="center">长江大学.磁共振技术与应用实验室</h3>

<h3 align="center">官方地址</h3>
<p align="center"><a href="http://www.nmrlog.com">www.nmrlog.com</a></p>

---

## 仓库内容

| 目录 | 说明 |
| --- | --- |
| [Mrta.NMRStudio](./Mrta.NMRStudio/README.md) | 低场核磁共振数据处理与分析平台开源测试代码 |
| Mrta.LabDataPro | 实验室低场核磁共振数据处理分析程序 |
| Mrta.WellloggingDataPro | 核磁共振测井处理分析程序 |
| Mrta.WellSiteDataPro | 井场（全直径岩心、井壁取心、岩屑）核磁共振扫描数据处理分析程序 |

## 闭源程序集文档

四个闭源程序集通过 NuGet 聚合包 `MRTALabAPI` 分发，以下文档说明其公开 API 与使用方法：

| 程序集 | 说明文档 |
| --- | --- |
| BaseCommon | [使用说明](./BaseCommon/Readme-Mrta.BaseCommon-2026.12.05.md) |
| BaseIO | [使用说明](./BaseIO/Readme-Mrta.BaseIO-2026.12.04.md) |
| BaseAL | [使用说明](./BaseAL/Readme-Mrta.BaseAL-2026.12.05.md) |
| BasePar | [使用说明](./BasePar/Readme-Mrta.BasePar-2026.12.05.md) |

## 许可概览

`Mrta.NMRStudio` 源码采用 Apache License 2.0；底层程序集（`BaseCommon`、`BaseAL`、`BaseIO`、`BasePar`）以闭源 NuGet 包 `MRTALabAPI` 分发，另有许可条款。详情见 [Mrta.NMRStudio 使用说明](./Mrta.NMRStudio/README.md#10-许可与边界)。