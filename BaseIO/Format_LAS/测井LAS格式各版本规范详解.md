# LAS（Log ASCII Standard）测井数据格式规范详解

> 整理自加拿大测井学会（CWLS, Canadian Well Logging Society）官方规范文档：LAS 1.2 规范文本（1990-09-01，1991-08-14 更新）、LAS 2.0 规范及 2014/2017 更新版、LAS 3.0 文件结构规范（Release 3.00，2000-06-06）。

---

## 一、标准概述与版本沿革

LAS（Log ASCII Standard，测井 ASCII 标准）是由**加拿大测井学会（CWLS）**制定并维护的数字测井数据存储与交换格式。20 世纪 80 年代末，个人计算机用户无法直接读取磁带上的 LIS（Log Information Standard）等二进制格式数据，CWLS 于 1989 年成立软盘委员会（Floppy Disk Committee）设计了 LAS 格式，定位为 LIS/DLIS 的"简明的、面向 PC 用户的版本"——仅面向**光学成像曲线（optically presented curves）**的交换，而原始计数率、波形等数据仍由 LIS/DLIS 承载。LAS 与 LIS/DLIS 是互补关系，各有用途。

### 版本沿革

| 版本 | 发布时间 | 定位 | 现状 |
|---|---|---|---|
| LAS 1.2 | 1989 年 8 月（规范文档 1990-09-01，1991-08-14 更新） | 首个正式版本，"软盘上的测井数据标准" | 老档案数据中仍常见 |
| LAS 2.0 | 1992 年 9 月（2014 年 1 月、2017 年 2 月两次官方更新） | 修正 1.2 的不一致之处，**测井曲线交换格式** | **目前绝对主流**，绝大多数软件的默认格式 |
| LAS 3.0 | 1999 年提出，2000 年 6 月 6 日发布 Release 3.00 | 重大重构，扩展为**井筒数据存储格式**（岩心、井斜、钻具、分层、测试等） | 向下兼容 2.0，但实际应用有限 |

**注意**：LAS 测井格式与激光雷达领域的 ASPRS LAS（.las 二进制点云格式）完全是两种格式，勿混淆。

### 通用结构要素（各版本共有）

- **段（Section）**：文件由若干段组成，每段以波浪号 `~`（ASCII 126）开头的段头行标识；1.2/2.0 中 `~` 后的第一个字母标识段类型。
- **注释行**：以 `#`（ASCII 35）为该行第一个非空格字符，可出现在数据段之前的任何位置。
- **行内结构**（头部信息行）：`助记符.单位 数值 :描述`，三个分隔符为——行内**第一个英文句点 `.`**、该句点后的**第一个空格**、行内**最后一个冒号 `:`**。
- **文件扩展名**：`.LAS`。
- **一文件一井、一个连续井段**：主测（main pass）与重复段（repeat section）应分为不同文件。

---

## 二、LAS 1.2 格式规范（1989）

**文档全称**：《LAS 1.2 — A Floppy Disk Standard for Log Data》，CWLS 软盘委员会，1990 年 9 月 1 日（1991 年 8 月 14 日更新）。

### 2.1 总体规定

1. 不指定软盘尺寸/密度（转换是容易的）；软盘须为 MS/DOS 或 PC/DOS 兼容。
2. 文件必须以 ASCII 书写；若采用压缩或二进制形式，软盘上必须附带可将其还原为 LAS 格式的可执行程序。
3. 单张软盘不得存放延续到下一张盘的"部分文件"；放不下的大文件必须拆分为多个独立文件（可按曲线拆分或按井段拆分）。
4. 所有文件以 `.LAS` 结尾。
5. LAS 是**最低标准**，允许用户和供应商在此基础上扩充。

### 2.2 段结构（6 种段）

各段**顺序不固定**，唯一硬性要求是**数据段必须为最后一段**。

| 段标识 | 名称 | 是否必需 | 内容 |
|---|---|---|---|
| `~V` | Version Information | 必需 | LAS 版本号、是否 wrap 模式 |
| `~W` | Well Information | 必需 | 井名、位置、起止深度等 |
| `~C` | Curve Information | 必需 | 曲线助记符、单位、定义（顺序与数据列一致） |
| `~P` | Parameter Information | 可选 | 参数或常数（如泥浆电阻率） |
| `~O` | Other Information | 可选 | 任意备注、注释 |
| `~A` | ASCII Log Data | 必需（末段） | 测井数据，深度在第一列，空格分隔 |

### 2.3 ~V 版本信息段

必须包含两行：

```
VERS.   1.2:   CWLS LOG ASCII STANDARD - VERSION 1.2
WRAP.    NO:   One line per depth step      （或 YES: Multiple lines per depth step）
```

- **WRAP = NO**：每个深度步一行，行长最大 **256 字符**（含回车换行）。
- **WRAP = YES**：深度值独占一行，其后数据行每行不超过 **80 字符**（含回车换行），且小数点须对齐便于阅读。

### 2.4 ~W 井信息段（1.2 特有的"反向"行格式）

**这是 1.2 与 2.0 最大的结构差异**：1.2 的 ~W 段行格式为 `助记符.单位 描述: 数值`——**描述在冒号前、数值在冒号后**，与 2.0 恰好相反（因此后续读数软件需对 1.2 的 ~W 段做特殊处理）。

必须包含的行（助记符固定）：`STRT`（起始深度）、`STOP`（终止深度）、`STEP`（采样步长）、`NULL`（空值，常用 -9999 或 -999.25）、`COMP`（公司）、`WELL`（井名）、`FLD`（油田）、`LOC`（位置）、`PROV`（省；加拿大以外可用 `CNTY`/`STAT`/`CTRY`）、`SRVC`（测井公司）、`DATE`（测井日期）、`UWI`（唯一井标识；加拿大以外可用 `API`）。

规则要点：

- `STRT` 可大于或小于 `STOP`；当起始深度大于终止深度时（如自 TD 向套管鞋方向），`STEP` 必须为**负值**；`STEP = 0` 表示变采样间隔。
- 深度小数位数不限。
- 允许附加任意行数的自定义行。

1.2 风格示例（注意冒号前后内容的位置）：

```
~Well Information Section
#MNEM.UNIT	Data Type	Information
#---------	-------------	------------------------------
STRT.M           635.0000:
STOP.M           400.0000:
STEP.M            -0.1250:
NULL.             -999.25:
COMP.             COMPANY:      ANY OIL COMPANY INC.
WELL.                WELL:      ANY ET AL A9-16-49-20
FLD .               FIELD:      EDAM
LOC .            LOCATION:      A9-16-49-20W3M
PROV.            PROVINCE:      SASKATCHEWAN
SRVC.     SERVICE COMPANY:      ANY LOGGING COMPANY INC.
DATE.            LOG DATE:      13-DEC-86
UWI .      UNIQUE WELL ID:      100091604920W300
```

### 2.5 ~C 曲线信息段

- 必需；按曲线在数据段中出现的顺序逐行描述。
- 助记符不限制，但必须在该行内给出定义；API 编码可选。
- 本段描述的曲线必须实际存在于数据段中；**第一条曲线通常为深度**。

### 2.6 ~P 参数信息段（可选）

定义与本井有关的各类参数/常数（如井底温度 BHT、钻头直径 BS、泥浆密度 FD、骨架密度 MDEN、阿尔奇公式常数等）。助记符不限但须定义；行数不限。

### 2.7 ~O 其他信息段（可选）

自由文本备注段，无格式要求。

### 2.8 ~A ASCII 数据段

- 永远为文件最后一段；深度在第一列；各列之间至少一个空格分隔。
- 非 wrap 模式行长上限 256 字符；wrap 模式下深度独占一行、数据行 ≤80 字符。
- **不允许使用指数形式**（可通过在 ~C 段改变单位来规避）。

### 2.9 配套工具

CWLS 同期提供 REFORMAT（提取井段/曲线、反转深度方向、改采样率、wrap/unwrap 转换等）与 CERTIFY（合规性校验）两个程序（Robin Winsor 编写），作为标准的辅助工具。

---

## 三、LAS 2.0 格式规范（1992 年 9 月）

**文档全称**：《LAS Version 2.0: A Digital Standard for Logs》，CWLS；后有官方更新版（2014 年 1 月、2017 年 2 月，由 LAS 委员会 C. Struyk 等维护）。

2.0 是为修正 1.2 的若干不一致之处而发布的版本，三十余年来一直是行业事实标准。其段结构与 1.2 相同（`~V ~W ~C ~P ~O ~A`），但**规范化、严格化**了行格式。

### 3.1 相对 1.2 的核心变化

1. **~W 段行格式"转正"**：改为 `助记符.单位 数值 :描述`——数值在最后一个冒号**之前**、描述在冒号**之后**（1.2 正好相反）。这是读写程序区分 1.2/2.0 的关键点。
2. **明确行内三分隔符规则**：非注释行的分隔符为——行内第一个句点 `.`、该句点后的第一个空格、行内最后一个冒号 `:`。因此描述文字中可以安全出现冒号，解析器只认最后一个。
3. **索引概念扩展**：数据列的索引（第一列）可以是**深度（depth）或时间（time）**，2.0 文档还允许"index"序号；索引逻辑顺序可增可减。
4. **一文件一个连续井段**：重复段与主测各存一个文件。
5. **字符集限定**：仅允许 ASCII 13（CR）、10（LF）、32–126；行以 CR+LF 结束（最后一行除外）。读取程序遇非法字符建议转为空格（Tab 等直接删除会引起错位）。

### 3.2 ~V 段

```
VERS.   2.0 : CWLS LOG ASCII STANDARD - VERSION 2.0
WRAP.    NO : One line per depth step      （或 YES: Multiple lines per depth step）
```

- 必需且必须是文件第一段；一个文件只允许一个 ~V 段。

### 3.3 ~W 段

必需行同 1.2（STRT/STOP/STEP/NULL/COMP/WELL/FLD/LOC/PROV 或 CNTY/STAT/CTRY/SRVC/DATE/UWI 或 API），但格式为现代顺序：

```
STRT.M        1670.0000 : START DEPTH
STOP.M        1660.0000 : STOP DEPTH
STEP.M        -0.1250   : STEP
NULL.         -999.25   : NULL VALUE
COMP.   ANY OIL COMPANY INC. : COMPANY
...
```

- 若索引为深度，单位必须为 `M`（米）或 `F`/`FT`（英尺），且 STRT/STOP/STEP 与 ~C 段第一条（索引通道）的单位必须一致。
- 深度（时间、序号）的起始值除以步长值**必须为整数**；不允许对深度值做四舍五入。

### 3.4 ~C 段

- 必需；每行一条曲线，顺序与数据列一致；可带 API 编码（如 `DT .US/M  60 520 32 00 : 2  SONIC TRANSIT TIME`）。
- 第一条通道为索引通道。

### 3.5 ~P 段（可选）与 ~O 段（可选）

与 1.2 相同：~P 定义整井参数（数值或文本均可，行数不限）；~O 为自由备注。

### 3.6 ~A 数据段

- 索引值永远在第一列；各列至少以一个空格（ASCII 32）分隔。
- 所有数值必须是浮点或长整型；**不支持文本或指数格式**。
- WRAP = YES 时深度独占一行、数据行 ≤80 字符；WRAP = NO 时每个深度步一行。

### 3.7 官方更新要点（2014-01 / 2017-02）

CWLS 对 LAS 2.0 发布了更新文档，主要修改与澄清：

1. **取消行长限制**（变更）：早期因计算机能力限制规定非 wrap 行最长 256 字符，现已取消；WRAP YES（80 字符）定义保留，仅为向后兼容。
2. **深度值÷步长必须为整数**（澄清）。
3. **不允许对深度值做舍入**（澄清）。
4. **重申三分隔符规则**（澄清）。
5. **索引通道助记符限定**（变更）：索引通道只允许 `DEPT`、`DEPTH`、`TIME`、`INDEX` 四个助记符。
6. **日期/时间可用数值形式表达**：允许采用 ISO 8601 等数字形式写入 LAS 2.0 文件。

### 3.8 完整 LAS 2.0 示例

```
~VERSION INFORMATION
 VERS.                  2.0 : CWLS LOG ASCII STANDARD -VERSION 2.0
 WRAP.                  NO  : ONE LINE PER DEPTH STEP
~WELL INFORMATION
#MNEM.UNIT              DATA                   DESCRIPTION
#----- -----            ----------             ---------------------
 STRT.M                 1670.0000              : START DEPTH
 STOP.M                 1660.0000              : STOP DEPTH
 STEP.M                 -0.1250                : STEP
 NULL.                  -999.25                : NULL VALUE
 COMP.      ANY OIL COMPANY INC.              : COMPANY
 WELL.      ANY ET AL 12-34-12-34             : WELL
 FLD .      WILDCAT                           : FIELD
 LOC .      12-34-12-34W5M                    : LOCATION
 PROV.      ALBERTA                           : PROVINCE
 SRVC.      ANY LOGGING COMPANY INC.          : SERVICE COMPANY
 DATE.      13-DEC-86                         : LOG DATE
 UWI .      100123401234W500                  : UNIQUE WELL ID
~CURVE INFORMATION
#MNEM.UNIT             API CODES               CURVE DESCRIPTION
#---------             -----------------       --------------------------
 DEPT.M                                       :  1  DEPTH
 DT  .US/M              60 520 32 00          :  2  SONIC TRANSIT TIME
 RHOB.K/M3              45 350 01 00          :  3  BULK DENSITY
 NPHI.V/V               42 890 00 00          :  4  NEUTRON POROSITY
~PARAMETER INFORMATION
#MNEM.UNIT             VALUE                   DESCRIPTION
#---------             -------------           --------------------------
 MUD .                  GEL CHEM               :  MUD TYPE
 BHT .DEGC              35.5000                :  BOTTOM HOLE TEMPERATURE
 BS  .MM                200.0000               :  BIT SIZE
 RMF .OHMM              0.2160                 :  MUD FILTRATE RESISTIVITY
~OTHER
     Note: The logging tools became stuck at 625 metres causing the data
     between 625 metres and 615 metres to be invalid.
~A  DEPTH     DT       RHOB     NPHI
1670.000   123.450 2550.000    0.450
1669.875   123.450 2550.000    0.450
1669.750   123.450 2550.000    0.450
```

---

## 四、LAS 3.0 格式规范（Release 3.00，2000 年 6 月 6 日）

**文档全称**：《LAS — Log ASCII Standard, Document #1 – File Structures, Release 3.00》（Kenneth Heslop 等，CWLS 与 PPDM 联合资助）。

3.0 最初只想对 2.0 做小改以容纳多趟测井等数据，最终演变为**重大重构**：从"测井曲线交换格式"升级为"**井筒数据存储格式**"。它与 2.0 **向下兼容**——规范的 3.0 文件中，2.0 读数程序会忽略其不认识的 3.0 数据项，仅读取测井曲线部分。仅用于测井曲线时，3.0 与旧版本差别不大。

### 4.1 主要新特性（相对 2.0）

1. **新增数据类型**：岩心（Core）、井斜（Inclinometry）、钻井（Drilling）、地层分层（Tops）、测试（Test）等。
2. **"结构规则"与"内容规则"分离**：3.0 文档一（File Structures）只规定文件结构；各组织可自行定义内容规范。
3. **新的分隔符与结构**：数据可用**空格、逗号或 Tab** 分隔（由 ~Version 段的 `DLM` 参数指定）。
4. **支持一维、二维、三维数组**（如倾角仪极板阵列数据）。
5. **支持多趟测量（Multiple Runs）**。
6. **参数分段（Parameter Zoning）**。
7. **数据格式扩展**：浮点、整型、字符串、指数、日期时间、度分秒（通过行尾 `{格式}` 字段声明；缺省为浮点）。
8. **参数行结构扩展**：`MNEM.UNIT VALUE :DESCRIPTION {Format}|Association`——新增 `{格式}` 和 `|关联` 两个可选字段。
9. **取消 WRAP YES**：数据行不再有行长限制，WRAP 在 3.0 中唯一合法值为 `NO`。
10. **取消 ~Other 段**：原放备注类信息必须放入用户自定义的 Parameter Data 或 Column Data 段。

### 4.2 文件骨架：段组（Section Set）模型

- `~Version` 与 `~Well` 两个段**必需**，且必须是文件的**第一、第二段**；一个文件只描述一口井。
- 此后按**数据类型**成组出现，每组最多三个段，顺序固定为：

```
~X_Parameter      （参数段；除 Log 数据外均可选）
~X_Definition     （列定义段；逐列描述通道名、单位、编码、描述、格式）
~X_Data |X_Definition   （列数据段；段头须用竖线 | 关联其列定义段名）
```

- 列定义段与列数据段**必须成对出现**且定义在前；参数段若使用必须位于其列定义段之前。
- 每个 3.0 文件至少要有一个已定义类型或用户自定义类型的完整段组。

### 4.3 六种预定义数据类型（根段名）

| 数据类型 | 段组示例 |
|---|---|
| Log（测井） | `~Parameter`、`~Curve`、`~ASCII`（**例外**：保留 2.0 旧段名，不加后缀；也可用 `~Log_...` 形式） |
| Core（岩心） | `~Core_Parameter`、`~Core_Definition`、`~Core_Data` |
| Inclinometry（井斜） | `~Inclinometry_Parameter`、`_Definition`、`_Data` |
| Drilling（钻井） | `~Drilling_Parameter`、`_Definition`、`_Data` |
| Tops（地层分层） | `~Tops_Parameter`、`_Definition`、`_Data` |
| Test（测试） | `~Test_Parameter`、`_Definition`、`_Data` |

用户可按同一规则自定义新类型（如 `~NewSection_Parameter` 等）。

### 4.4 ~Version 段（3.0）

前三个参数行必须为 `VERS`、`WRAP`、`DLM`：

```
~Version
VERS.  3.0 : CWLS LOG ASCII STANDARD - VERSION 3.0
WRAP.   NO : Line length not restricted
DLM.  SPACE : Delimiter between data columns      （可选值：SPACE / COMMA / TAB）
```

- `DLM` 的值必须是单词（SPACE=ASCII 32，COMMA=ASCII 44，TAB=ASCII 9），不写时默认为空格分隔。
- 全文件所有段必须实际使用 DLM 指定的分隔字符。
- 本段只放与文件/LAS 标准本身有关的信息；井相关信息必须放到相应段中。

### 4.5 列数据行规则（3.0）

- 每行数据项数 = 匹配列定义段的定义行数；分隔符数 = 数据项数 − 1。
- **空格分隔**：连续空格视为一个分隔符；数据项**不允许缺失**（空值必须显式写 NULL 值）。
- **逗号/Tab 分隔**：允许缺值——连续两个分隔符之间的缺失项按 ~Well 段 `NULL` 参数的值解释（如 `1000.00,,46.09,` 等价于对应位置填 -999.25）。若首通道是索引通道，则首项不得为空。
- 数据项本身含分隔字符时，须用一对双引号整体包围。
- 空白行和注释行在列数据段内只允许出现在**首行数据之前或末行数据之后**；通道名可以作为注释行放在段头行附近。

### 4.6 关联机制（Association）

- 数据段段头：`~Core_Data |Core_Definition`——竖线后给出其列定义段的完整段名，使解析程序能可靠配对。
- 参数/定义行尾部可用 `|助记符1,助记符2...` 关联文件中其他参数行或定义行（如某参数仅适用于某趟测量、某井段——配合 Parameter Zoning 使用）。
- 列数据行和注释不能携带关联。

### 4.7 3.0 文件示意

```
~Version
VERS. 3.0 : CWLS LOG ASCII STANDARD - VERSION 3.0
WRAP.  NO : Line length not restricted
DLM. COMMA : Comma delimited data
~Well
...（井标识、位置、NULL 等参数行）...
# ---------- 测井数据组 ----------
~Parameter
 BHT .DEGC 67.0 : Bottom Hole Temperature
~Curve
 DEPT.M  : Depth
 GR .GAPI : Gamma Ray
~ASCII |Curve
1670.0, 45.6
1669.9, 47.1
# ---------- 分层数据组 ----------
~Tops_Definition
 TOP .M : Top Depth {F}
 NAME.  : Formation Name {S}
~Tops_Data |Tops_Definition
1234.0,"Belly River"
```

---

## 五、三版本对比速查表

| 维度 | LAS 1.2（1989） | LAS 2.0（1992，2014/2017 更新） | LAS 3.0（2000） |
|---|---|---|---|
| 定位 | 软盘测井曲线分发 | 测井曲线交换 | 井筒综合数据存储 |
| 段 | ~V ~W ~C ~P ~O ~A | 同 1.2 | ~Version ~Well + 按数据类型的段组 |
| 段顺序 | 仅数据段须在最后 | ~V 必须为第一段 | ~Version、~Well 必须为前两段 |
| ~W 行格式 | 描述在冒号前、值在冒号后（反向） | 值在冒号前、描述在最后冒号后 | 同 2.0，且可带 {格式}/\|关联 |
| 分隔符 | 空格 | 空格 | 空格/逗号/Tab（DLM 指定） |
| 行长限制 | 非 wrap ≤256 字符；wrap 数据行 ≤80 | 同 1.2；2017 更新取消非 wrap 行长限制 | 无限制（WRAP 只允许 NO） |
| 索引 | 深度（第一列） | 深度/时间/序号；助记符限 DEPT/DEPTH/TIME/INDEX | 深度/时间，或非索引离散测量 |
| 数据类型 | 数值（禁指数） | 浮点/长整型 | 浮点/整型/字符串/指数/日期时间/度分秒 |
| 多数据集 | 不支持（一文件一段数据） | 不支持 | 支持（多段组、多趟、数组） |
| ~Other 段 | 可选 | 可选 | **取消** |
| 兼容性 | — | 可读 1.2（~W 段需特殊处理） | 向下兼容 2.0 |

## 六、实务建议

1. **交换数据首选 LAS 2.0**：目前所有主流软件（Petrel、Techlog、Geolog、IP 等）对 2.0 支持最完善；3.0 虽功能强但落地支持有限，许多解析库只能读取其测井段组而忽略其他数据类型。
2. **读老文件注意 1.2 的 ~W 反向格式**：值和描述的位置与 2.0 相反，解析器需按 VERS 行分别处理。
3. **WRAP 是常见导数失败原因**：曲线多、WRAP YES 的老文件，部分软件读不进来，先用工具 unwrap。
4. **常用工具/库**：CWLS 官方 LasApps（校验 Certify、格式转换 1.2↔2.0、3.0→2.0、重采样、单位换算等）；Python 生态有 `lasio`、`welly`、`lasfile`（支持读 1.2/2.0/3.0，写 3.0 尚不完善）；R 生态有 `lastools`（1.2/2.0）。
5. **深度一致性**：STRT÷STEP 必须为整数、深度值不得舍入——自建导出程序时这是最常见的合规错误。

## 七、参考资料

> 原 CWLS 官方域名 `cwls.org` 已失效（现指向无关站点），以下规范文本改用开源项目 `lasio` 在 GitHub 保存的官方规范副本。

- LAS 1.2 规范文本（LAS12_Standards.txt）：https://raw.githubusercontent.com/kinverarity1/lasio/main/standards/LAS12_Standards.txt
- LAS 2.0 更新版（2017-02）：https://kcpetrophysics.mynucleus.ca/LAS_2_Documentation_Feb2017.pdf （CWLS 官网同名文档 Las2_Update_Feb2017.pdf）
- LAS 2.0 更新版（2014-01，稳定镜像）：https://raw.githubusercontent.com/kinverarity1/lasio/main/standards/LAS_20_Update_Jan2014.pdf
- LAS 3.0 文件结构规范（Release 3.00）：https://raw.githubusercontent.com/kinverarity1/lasio/main/standards/LAS_3_File_Structure.pdf
- USGS LAS 格式介绍：https://www.usgs.gov/programs/national-geological-and-geophysical-data-preservation-program/las-format
