namespace ChemEquation.Services;

/// <summary>
/// 元素（周期表中的一个格子）。
/// </summary>
/// <param name="Z">原子序数</param>
/// <param name="Symbol">元素符号</param>
/// <param name="Name">中文名称，超重元素可能为空</param>
/// <param name="Mass">相对原子质量</param>
/// <param name="Period">周期（1-7）</param>
/// <param name="Group">族（1-18），镧系/锕系为 0</param>
/// <param name="Block">是否为 f 区（镧系、锕系），用于单独排布</param>
public sealed record Element(int Z, string Symbol, string Name, double Mass, int Period, int Group, bool Block = false)
{
    public string DisplayName => string.IsNullOrEmpty(Name) ? Symbol : Name;
}

/// <summary>
/// 元素周期表数据与常用化合价数据。
/// </summary>
public static class PeriodicTable
{
    /// <summary>
    /// 118 种元素。
    /// </summary>
    public static readonly Element[] All =
    [
        new(1, "H", "氢", 1.008, 1, 1),
        new(2, "He", "氦", 4.003, 1, 18),
        new(3, "Li", "锂", 6.94, 2, 1),
        new(4, "Be", "铍", 9.012, 2, 2),
        new(5, "B", "硼", 10.81, 2, 13),
        new(6, "C", "碳", 12.011, 2, 14),
        new(7, "N", "氮", 14.007, 2, 15),
        new(8, "O", "氧", 15.999, 2, 16),
        new(9, "F", "氟", 18.998, 2, 17),
        new(10, "Ne", "氖", 20.180, 2, 18),
        new(11, "Na", "钠", 22.990, 3, 1),
        new(12, "Mg", "镁", 24.305, 3, 2),
        new(13, "Al", "铝", 26.982, 3, 13),
        new(14, "Si", "硅", 28.085, 3, 14),
        new(15, "P", "磷", 30.974, 3, 15),
        new(16, "S", "硫", 32.06, 3, 16),
        new(17, "Cl", "氯", 35.45, 3, 17),
        new(18, "Ar", "氩", 39.948, 3, 18),
        new(19, "K", "钾", 39.098, 4, 1),
        new(20, "Ca", "钙", 40.078, 4, 2),
        new(21, "Sc", "钪", 44.956, 4, 3),
        new(22, "Ti", "钛", 47.867, 4, 4),
        new(23, "V", "钒", 50.942, 4, 5),
        new(24, "Cr", "铬", 51.996, 4, 6),
        new(25, "Mn", "锰", 54.938, 4, 7),
        new(26, "Fe", "铁", 55.845, 4, 8),
        new(27, "Co", "钴", 58.933, 4, 9),
        new(28, "Ni", "镍", 58.693, 4, 10),
        new(29, "Cu", "铜", 63.546, 4, 11),
        new(30, "Zn", "锌", 65.38, 4, 12),
        new(31, "Ga", "镓", 69.723, 4, 13),
        new(32, "Ge", "锗", 72.630, 4, 14),
        new(33, "As", "砷", 74.922, 4, 15),
        new(34, "Se", "硒", 78.971, 4, 16),
        new(35, "Br", "溴", 79.904, 4, 17),
        new(36, "Kr", "氪", 83.798, 4, 18),
        new(37, "Rb", "铷", 85.468, 5, 1),
        new(38, "Sr", "锶", 87.62, 5, 2),
        new(39, "Y", "钇", 88.906, 5, 3),
        new(40, "Zr", "锆", 91.224, 5, 4),
        new(41, "Nb", "铌", 92.906, 5, 5),
        new(42, "Mo", "钼", 95.95, 5, 6),
        new(43, "Tc", "锝", 98, 5, 7),
        new(44, "Ru", "钌", 101.07, 5, 8),
        new(45, "Rh", "铑", 102.91, 5, 9),
        new(46, "Pd", "钯", 106.42, 5, 10),
        new(47, "Ag", "银", 107.87, 5, 11),
        new(48, "Cd", "镉", 112.41, 5, 12),
        new(49, "In", "铟", 114.82, 5, 13),
        new(50, "Sn", "锡", 118.71, 5, 14),
        new(51, "Sb", "锑", 121.76, 5, 15),
        new(52, "Te", "碲", 127.60, 5, 16),
        new(53, "I", "碘", 126.90, 5, 17),
        new(54, "Xe", "氙", 131.29, 5, 18),
        new(55, "Cs", "铯", 132.91, 6, 1),
        new(56, "Ba", "钡", 137.33, 6, 2),
        new(57, "La", "镧", 138.91, 6, 0, true),
        new(58, "Ce", "铈", 140.12, 6, 0, true),
        new(59, "Pr", "镨", 140.91, 6, 0, true),
        new(60, "Nd", "钕", 144.24, 6, 0, true),
        new(61, "Pm", "钷", 145, 6, 0, true),
        new(62, "Sm", "钐", 150.36, 6, 0, true),
        new(63, "Eu", "铕", 151.96, 6, 0, true),
        new(64, "Gd", "钆", 157.25, 6, 0, true),
        new(65, "Tb", "铽", 158.93, 6, 0, true),
        new(66, "Dy", "镝", 162.50, 6, 0, true),
        new(67, "Ho", "钬", 164.93, 6, 0, true),
        new(68, "Er", "铒", 167.26, 6, 0, true),
        new(69, "Tm", "铥", 168.93, 6, 0, true),
        new(70, "Yb", "镱", 173.05, 6, 0, true),
        new(71, "Lu", "镥", 174.97, 6, 0, true),
        new(72, "Hf", "铪", 178.49, 6, 4),
        new(73, "Ta", "钽", 180.95, 6, 5),
        new(74, "W", "钨", 183.84, 6, 6),
        new(75, "Re", "铼", 186.21, 6, 7),
        new(76, "Os", "锇", 190.23, 6, 8),
        new(77, "Ir", "铱", 192.22, 6, 9),
        new(78, "Pt", "铂", 195.08, 6, 10),
        new(79, "Au", "金", 196.97, 6, 11),
        new(80, "Hg", "汞", 200.59, 6, 12),
        new(81, "Tl", "铊", 204.38, 6, 13),
        new(82, "Pb", "铅", 207.2, 6, 14),
        new(83, "Bi", "铋", 208.98, 6, 15),
        new(84, "Po", "钋", 209, 6, 16),
        new(85, "At", "砹", 210, 6, 17),
        new(86, "Rn", "氡", 222, 6, 18),
        new(87, "Fr", "钫", 223, 7, 1),
        new(88, "Ra", "镭", 226, 7, 2),
        new(89, "Ac", "锕", 227, 7, 0, true),
        new(90, "Th", "钍", 232.04, 7, 0, true),
        new(91, "Pa", "镤", 231.04, 7, 0, true),
        new(92, "U", "铀", 238.03, 7, 0, true),
        new(93, "Np", "镎", 237, 7, 0, true),
        new(94, "Pu", "钚", 244, 7, 0, true),
        new(95, "Am", "镅", 243, 7, 0, true),
        new(96, "Cm", "锔", 247, 7, 0, true),
        new(97, "Bk", "锫", 247, 7, 0, true),
        new(98, "Cf", "锎", 251, 7, 0, true),
        new(99, "Es", "锿", 252, 7, 0, true),
        new(100, "Fm", "镄", 257, 7, 0, true),
        new(101, "Md", "钔", 258, 7, 0, true),
        new(102, "No", "锘", 259, 7, 0, true),
        new(103, "Lr", "铹", 266, 7, 0, true),
        new(104, "Rf", "", 267, 7, 4),
        new(105, "Db", "", 268, 7, 5),
        new(106, "Sg", "", 269, 7, 6),
        new(107, "Bh", "", 270, 7, 7),
        new(108, "Hs", "", 269, 7, 8),
        new(109, "Mt", "", 278, 7, 9),
        new(110, "Ds", "", 281, 7, 10),
        new(111, "Rg", "", 282, 7, 11),
        new(112, "Cn", "", 285, 7, 12),
        new(113, "Nh", "", 286, 7, 13),
        new(114, "Fl", "", 289, 7, 14),
        new(115, "Mc", "", 290, 7, 15),
        new(116, "Lv", "", 293, 7, 16),
        new(117, "Ts", "", 294, 7, 17),
        new(118, "Og", "", 294, 7, 18)
    ];

    /// <summary>
    /// 全部元素符号，用于校验化学式中的元素是否合法。
    /// </summary>
    public static readonly HashSet<string> Symbols = new(All.Select(x => x.Symbol));

    private static readonly Dictionary<string, Element> BySymbol =
        All.ToDictionary(x => x.Symbol, StringComparer.Ordinal);

    public static Element? Find(string symbol) =>
        BySymbol.TryGetValue(symbol, out var e) ? e : null;

    /// <summary>
    /// 非金属元素（含稀有气体与类金属）。不在其中的都按金属处理。
    /// </summary>
    public static readonly HashSet<string> Nonmetals = new(StringComparer.Ordinal)
    {
        "H", "He", "B", "C", "N", "O", "F", "Ne",
        "Si", "P", "S", "Cl", "Ar", "Ge", "As", "Se", "Br", "Kr",
        "Sb", "Te", "I", "Xe", "At", "Rn"
    };

    public static bool IsMetal(string symbol) => !Nonmetals.Contains(symbol);

    /// <summary>
    /// 鲍林电负性，用于判断两种非金属之间的书写顺序（数值小的写在左边）。
    /// </summary>
    public static readonly Dictionary<string, double> Electronegativity = new(StringComparer.Ordinal)
    {
        ["H"] = 2.20, ["B"] = 2.04, ["C"] = 2.55, ["N"] = 3.04, ["O"] = 3.44, ["F"] = 3.98,
        ["Si"] = 1.90, ["P"] = 2.19, ["S"] = 2.58, ["Cl"] = 3.16,
        ["Ge"] = 2.01, ["As"] = 2.18, ["Se"] = 2.55, ["Br"] = 2.96,
        ["Sb"] = 2.05, ["Te"] = 2.10, ["I"] = 2.66, ["At"] = 2.20
    };
}

/// <summary>
/// 常用化合价条目。
/// </summary>
/// <param name="Name">物质或元素</param>
/// <param name="Valence">常见化合价</param>
/// <param name="Note">说明</param>
public sealed record ValenceEntry(string Name, string Valence, string Note);

/// <summary>
/// 常用元素化合价与常见离子。
/// </summary>
public static class ValenceTable
{
    public static readonly ValenceEntry[] CommonValences =
    [
        new("H", "+1", "与非金属化合时显 +1，与活泼金属形成氢化物时显 -1"),
        new("O", "-2", "一般显 -2；在 H₂O₂ 中为 -1"),
        new("Na", "+1", "碱金属，只有 +1"),
        new("K", "+1", "碱金属，只有 +1"),
        new("Ag", "+1", "常见 +1"),
        new("Ca", "+2", "碱土金属，+2"),
        new("Mg", "+2", "碱土金属，+2"),
        new("Ba", "+2", "碱土金属，+2"),
        new("Al", "+3", "铝，+3"),
        new("Zn", "+2", "锌，+2"),
        new("Fe", "+2 / +3", "亚铁 +2，铁 +3"),
        new("Cu", "+1 / +2", "亚铜 +1，铜 +2"),
        new("Cl", "-1 / +1 / +5 / +7", "氯化物中 -1，含氧酸中可为 +1、+5、+7"),
        new("S", "-2 / +4 / +6", "硫化物 -2，SO₂ 中 +4，硫酸盐 +6"),
        new("N", "-3 / +2 / +4 / +5", "NH₃ 中 -3，NO +2，NO₂ +4，硝酸盐 +5"),
        new("C", "-4 / +2 / +4", "CH₄ 中 -4，CO +2，CO₂ +4"),
        new("P", "-3 / +5", "PH₃ 中 -3，磷酸盐 +5"),
        new("Mn", "+2 / +4 / +6 / +7", "Mn²⁺、MnO₂ 中 +4、MnO₄²⁻ 中 +6、MnO₄⁻ 中 +7"),
        new("Cr", "+2 / +3 / +6", "Cr³⁺，重铬酸盐中 +6")
    ];

    public static readonly ValenceEntry[] CommonIons =
    [
        new("OH⁻", "-1", "氢氧根"),
        new("NO₃⁻", "-1", "硝酸根"),
        new("Cl⁻", "-1", "氯离子"),
        new("HCO₃⁻", "-1", "碳酸氢根"),
        new("MnO₄⁻", "-1", "高锰酸根"),
        new("SO₄²⁻", "-2", "硫酸根"),
        new("CO₃²⁻", "-2", "碳酸根"),
        new("SiO₃²⁻", "-2", "硅酸根"),
        new("PO₄³⁻", "-3", "磷酸根"),
        new("NH₄⁺", "+1", "铵根"),
        new("H⁺", "+1", "氢离子"),
        new("Na⁺", "+1", "钠离子"),
        new("K⁺", "+1", "钾离子"),
        new("Ca²⁺", "+2", "钙离子"),
        new("Mg²⁺", "+2", "镁离子"),
        new("Ba²⁺", "+2", "钡离子"),
        new("Cu²⁺", "+2", "铜离子"),
        new("Zn²⁺", "+2", "锌离子"),
        new("Fe²⁺", "+2", "亚铁离子"),
        new("Fe³⁺", "+3", "铁离子"),
        new("Al³⁺", "+3", "铝离子")
    ];
}
