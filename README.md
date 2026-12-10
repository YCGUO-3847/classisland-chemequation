用ds写的一个班岛插件
# 化学方程式 · ClassIsland 插件

在 ClassIsland 桌面上提供化学方程式练习面板：配平校验、随手输入、化合价与元素周期表查阅。

## 功能

- **桌面小窗**：启动 ClassIsland 后出现在屏幕左侧居中的紫色方形「化」按钮。
  - 单击打开主窗口；按住拖动可移动；右下角小方块可拖动缩放。
  - 位置和大小会记住（保存在插件配置目录的 `launcher.json`）。
  - 右键菜单：打开化学方程式 / 隐藏小窗。
- **主界面组件**：`化学方程式` 组件，可在【应用设置】→【组件】里拖到主界面，点「化」打开主窗口。
- **方程式编辑**：每条方程式为 `（系数）化学式 ＋ （系数）化学式 ＝ （系数）化学式`。
  - 「＋ 反应物」「＋ 生成物」可在同侧继续追加项，「＋」按钮也可追加。
  - 系数留空按 1 计算。
- **校验**：`校验本行` 单独检查，`校验全部` 汇总结果。
  - 检查系数是否为正整数、化学式是否合法（元素符号、括号配对）、左右两边每种元素的原子数是否守恒。
  - 结果用颜色标注，未配平时会列出差异，如 `O：左 2 / 右 1`。
- **书写顺序检查**：化学式必须按「金属在左、非金属在右」书写。
  - 金属元素出现在非金属/酸根右侧会报错，例如 `OCa` → `金属元素 Ca 应写在非金属元素 O 的左侧`。
  - 两种非金属之间按非金属性（鲍林电负性）由弱到强排列，例如 `CO2` 合法、`O2C` 报错。
  - 括号基团按酸根（阴离子）处理，`Ca(OH)2`、`Al2(SO4)3` 合法，`(OH)2Ca` 报错。
  - 氢的位置两种写法都常见（`HCl` 与 `CH4`），因此不强制左右。
- **小键盘**：数字、`( )`、`+`、`=`、字母 A–Z、退格与清空，输入到最近一次点击的输入框。
  - **大写锁定**：左下角按钮在「大写 / 小写」间切换，小写时字母键输入 `a`–`z`。
  - **↑ / ↓**：插入气体与沉淀符号，只能标在生成物上。
- **气体与沉淀标记**：
  - `↑` 表示生成物为气体，要求反应物中没有气体；`↓` 表示生成物为固体（沉淀），要求反应物中没有固体。
  - 标在反应物上会报错：`气体（↑）与沉淀（↓）符号只能标在生成物一侧`。
  - 与反应物冲突会报错：`生成物 CO2 标了 ↑，但反应物中已有气体 O2`、`生成物 Ca(OH)2 标了 ↓，但反应物中已有固体 CaO`。
  - 标记必须写在化学式末尾，`H2↑O` 会报错。
- **化合价**：常用元素化合价与常见离子表（仅查阅）。
- **元素周期表**：独立窗口，118 种元素按周期表排布，点击查看名称、原子序数、相对原子质量。

## 目录

```
ChemEquation/
├── ChemEquation.csproj
├── manifest.yml
├── icon.png
├── LICENSE
├── Plugin.cs                    # 插件入口，注册组件、订阅 AppStarted
├── Services/
│   ├── Chemistry.cs             # 化学式解析、书写顺序与配平校验
│   ├── PeriodicTable.cs         # 118 元素数据、电负性、化合价数据
│   └── States.cs                # 常见气体/难溶固体分类（↑ ↓ 校验用）
├── Views/
│   ├── ChemWindow.cs            # 主窗口与键盘
│   ├── EquationRow.cs           # 单条方程式控件
│   ├── LauncherWindow.cs        # 桌面「化」字小窗
│   ├── ChemComponent.cs         # 主界面组件
│   ├── PeriodicTableWindow.cs   # 元素周期表
│   ├── WindowManager.cs         # 窗口单例与配置持久化
│   ├── Palette.cs               # 配色
│   └── NativeMethods.cs         # SetWindowPos
├── tests/                       # 化学逻辑单元测试（控制台程序）
└── .github/workflows/build.yml  # 构建并产出 .cipx
```

界面全部用 C# 构建（未使用 XAML），避免插件场景下的 XAML 编译依赖问题。

## 构建

需要 .NET 8 SDK，并且能访问 nuget.org（插件 SDK 从 NuGet 还原）。

```powershell
dotnet build -c Debug
```

产物：

- `bin\Debug\net8.0\ChemEquation.dll`
- `cipx\ChemEquation.cipx`（插件包，zip 格式，安装用这个）

## 安装

把 `ChemEquation.cipx` 解压到 ClassIsland 的插件目录：

| ClassIsland 版本 | 插件目录 |
|---|---|
| 便携版 | `<ClassIsland 安装目录>\data\Plugins\classisland.chemequation\` |
| 安装版 | `%LOCALAPPDATA%\ClassIsland\Plugins\classisland.chemequation\` |

`.cipx` 实质是 zip，把后缀改成 `.zip` 后解压即可：

```powershell
$dest = "$env:LOCALAPPDATA\ClassIsland\Plugins\classisland.chemequation"
Remove-Item $dest -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $dest | Out-Null
Copy-Item .\cipx\ChemEquation.cipx .\ChemEquation.zip
Expand-Archive .\ChemEquation.zip -DestinationPath $dest -Force
```

重启 ClassIsland。插件配置保存在 `Config\Plugins\classisland.chemequation\`，
其中 `launcher.json` 记录小窗位置和大小。

## 测试

```powershell
dotnet run --project tests
```

测试直接引用 `Services/` 下的源码，不需要启动 ClassIsland。

覆盖：括号/方括号嵌套、系数留空、未知元素、括号不匹配、系数非法、多组已配平与未配平方程，
以及书写顺序（金属/非金属、酸根位置、H 例外）与 ↑/↓ 的语义校验。

## 许可

本项目以 [GNU General Public License v3.0](LICENSE) 发布。

## 已知限制

- 只处理中性物质，不支持离子电荷（如 `Fe3+`、`SO4^2-`）参与配平。
- 不识别物质名称，也不判断反应是否真实存在，只做原子守恒、书写顺序与标记语义校验。
- **书写顺序**规则按中学教材习惯实现：金属在左、非金属在右、酸根不能排在金属左侧、
  非金属之间按电负性由弱到强；氢的位置不强制。像 `NH3`（N 在左、H 在右）与 `HCl`（H 在左）
  两种习惯写法都能通过。超出这些规则的写法（如过氧化物 `H2O2`、配合物）不做特殊处理。
- **↑ / ↓** 用内置的常见气体/难溶固体表判断「反应物中是否已有气体/固体」，
  只列举了中学常见物质，拿不准的物质按「不是气体 / 不是固体」处理，避免误报；
  因此它不校验「这个生成物到底是不是气体」，只校验你标注的符号与反应物状态是否自洽。
- 化合价表与周期表为内置数据，仅供查阅，不可点选插入。
