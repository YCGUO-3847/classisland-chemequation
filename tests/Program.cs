using ChemEquation.Services;

var failures = 0;
var checks = 0;

void Check(string name, bool condition, string? detail = null)
{
    checks++;
    if (condition)
    {
        Console.WriteLine($"PASS  {name}");
        return;
    }

    failures++;
    Console.WriteLine($"FAIL  {name}{(detail is null ? "" : $" -> {detail}")}");
}

Dictionary<string, int> Parse(string formula)
{
    Chemistry.TryParseFormula(formula, out var atoms, out var error);
    if (error.Length > 0)
    {
        throw new InvalidOperationException(error);
    }

    return atoms;
}

string Fmt(Dictionary<string, int> atoms) =>
    string.Join(" ", atoms.OrderBy(x => x.Key).Select(x => $"{x.Key}{x.Value}"));

// 1. 基本化学式
Check("H2O 解析", Fmt(Parse("H2O")) == "H2 O1", Fmt(Parse("H2O")));
Check("Ca(OH)2 解析", Fmt(Parse("Ca(OH)2")) == "Ca1 H2 O2", Fmt(Parse("Ca(OH)2")));
Check("Al2(SO4)3 解析", Fmt(Parse("Al2(SO4)3")) == "Al2 O12 S3", Fmt(Parse("Al2(SO4)3")));
Check("Na2CO3 解析", Fmt(Parse("Na2CO3")) == "C1 Na2 O3", Fmt(Parse("Na2CO3")));
Check("嵌套括号 Ca3(PO4)2", Fmt(Parse("Ca3(PO4)2")) == "Ca3 O8 P2", Fmt(Parse("Ca3(PO4)2")));
Check("方括号 K4[Fe(CN)6]", Fmt(Parse("K4[Fe(CN)6]")) == "C6 Fe1 K4 N6", Fmt(Parse("K4[Fe(CN)6]")));

// 2. 非法化学式
Check("未知元素 Xy2O", !Chemistry.TryParseFormula("Xy2O", out _, out _));
Check("括号不匹配 Ca(OH2", !Chemistry.TryParseFormula("Ca(OH2", out _, out _));
Check("多余右括号 Ca)2", !Chemistry.TryParseFormula("Ca)2", out _, out _));
Check("化学式里带数字 2H2O", !Chemistry.TryParseFormula("2H2O", out _, out _));
Check("空化学式", !Chemistry.TryParseFormula("   ", out _, out _));

// 3. 配平校验
TermInput T(string coefficient, string formula) => new() { Coefficient = coefficient, Formula = formula };

var ok1 = Chemistry.Check([T("2", "H2"), T("1", "O2")], [T("2", "H2O")]);
Check("2H2 + O2 = 2H2O 已配平", ok1.Ok, ok1.Message);

var bad1 = Chemistry.Check([T("1", "H2"), T("1", "O2")], [T("1", "H2O")]);
Check("H2 + O2 = H2O 未配平", !bad1.Ok, bad1.Message);
Check("未配平提示含 O 差异", bad1.Message.Contains("O：左 2 / 右 1"), bad1.Message);

var ok2 = Chemistry.Check([T("4", "Fe"), T("3", "O2")], [T("2", "Fe2O3")]);
Check("4Fe + 3O2 = 2Fe2O3 已配平", ok2.Ok, ok2.Message);

var ok3 = Chemistry.Check([T("", "CaCO3")], [T("", "CaO"), T("", "CO2")]);
Check("空系数按 1 处理：CaCO3 = CaO + CO2", ok3.Ok, ok3.Message);

var ok4 = Chemistry.Check([T("1", "Ca(OH)2"), T("2", "HCl")], [T("1", "CaCl2"), T("2", "H2O")]);
Check("Ca(OH)2 + 2HCl = CaCl2 + 2H2O 已配平", ok4.Ok, ok4.Message);

var bad2 = Chemistry.Check([T("1", "Fe"), T("1", "O2")], [T("1", "Fe2O3")]);
Check("Fe + O2 = Fe2O3 未配平", !bad2.Ok, bad2.Message);

var badCoefficient = Chemistry.Check([T("0", "H2")], [T("1", "H2")]);
Check("系数 0 被拒绝", !badCoefficient.Ok, badCoefficient.Message);

var badCoefficientText = Chemistry.Check([T("abc", "H2")], [T("1", "H2")]);
Check("非数字系数被拒绝", !badCoefficientText.Ok, badCoefficientText.Message);

var emptyFormula = Chemistry.Check([T("1", "")], [T("1", "H2O")]);
Check("空化学式被拒绝", !emptyFormula.Ok, emptyFormula.Message);

var unbalanced2 = Chemistry.Check([T("1", "H2SO4"), T("2", "NaOH")], [T("1", "Na2SO4"), T("2", "H2O")]);
Check("H2SO4 + 2NaOH = Na2SO4 + 2H2O 已配平", unbalanced2.Ok, unbalanced2.Message);

// 5. 化学式书写顺序
Check("CaO 顺序正确", Chemistry.TryCheckOrder("CaO", out _));
Check("OCa 金属在右应报错", !Chemistry.TryCheckOrder("OCa", out var order1), order1);
Check("CO2 顺序正确", Chemistry.TryCheckOrder("CO2", out _));
Check("O2C 顺序错误", !Chemistry.TryCheckOrder("O2C", out var order2), order2);
Check("H2O 顺序（H 不强制）", Chemistry.TryCheckOrder("H2O", out _));
Check("HCl 顺序（H 可在左）", Chemistry.TryCheckOrder("HCl", out _));
Check("CH4 顺序（H 可在右）", Chemistry.TryCheckOrder("CH4", out _));
Check("NH3 顺序", Chemistry.TryCheckOrder("NH3", out _));
Check("Ca(OH)2 顺序", Chemistry.TryCheckOrder("Ca(OH)2", out _));
Check("Al2(SO4)3 顺序", Chemistry.TryCheckOrder("Al2(SO4)3", out _));
Check("(OH)2Ca 酸根在金属左侧应报错", !Chemistry.TryCheckOrder("(OH)2Ca", out var order3), order3);
Check("ClNa 非金属在左应报错", !Chemistry.TryCheckOrder("ClNa", out var order4), order4);
Check("K4[Fe(CN)6] 顺序", Chemistry.TryCheckOrder("K4[Fe(CN)6]", out _));

var orderInCheck = Chemistry.Check([T("1", "OCa")], [T("1", "CaO")]);
Check("校验结果包含书写顺序错误", !orderInCheck.Ok && orderInCheck.Message.Contains("书写顺序"), orderInCheck.Message);

// 6. ↑ / ↓ 标记
var okGas = Chemistry.Check([T("1", "CaCO3")], [T("1", "CaO"), T("1", "CO2↑")]);
Check("CaCO3 = CaO + CO2↑ 通过", okGas.Ok, okGas.Message);

var gasReactant = Chemistry.Check([T("1", "C"), T("1", "O2")], [T("1", "CO2↑")]);
Check("反应物已有气体时标 ↑ 应报错", !gasReactant.Ok, gasReactant.Message);

var markOnReactant = Chemistry.Check([T("1", "CO2↑")], [T("1", "CO2")]);
Check("反应物标 ↑ 应报错", !markOnReactant.Ok, markOnReactant.Message);

var okPrecipitate = Chemistry.Check([T("1", "CaCl2"), T("1", "Na2CO3")], [T("1", "CaCO3↓"), T("2", "NaCl")]);
Check("CaCl2 + Na2CO3 = CaCO3↓ + 2NaCl 通过", okPrecipitate.Ok, okPrecipitate.Message);

var solidReactant = Chemistry.Check([T("1", "CaO"), T("1", "H2O")], [T("1", "Ca(OH)2↓")]);
Check("反应物已有固体时标 ↓ 应报错", !solidReactant.Ok, solidReactant.Message);

var markMiddle = Chemistry.Check([T("1", "H2O")], [T("1", "H2↑O")]);
Check("↑ 不在末尾应报错", !markMiddle.Ok, markMiddle.Message);

// 7. 数据完整性
Check("元素数量为 118", PeriodicTable.All.Length == 118, PeriodicTable.All.Length.ToString());
Check("符号集合去重", PeriodicTable.Symbols.Count == 118, PeriodicTable.Symbols.Count.ToString());
Check("元素 26 是 Fe", PeriodicTable.All.First(x => x.Z == 26).Symbol == "Fe");
Check("元素 8 是 O", PeriodicTable.All.First(x => x.Z == 8).Symbol == "O");
Check("化合价表非空", ValenceTable.CommonValences.Length > 10);
Check("常见离子表非空", ValenceTable.CommonIons.Length > 10);

Console.WriteLine();
Console.WriteLine($"{checks - failures}/{checks} 通过，失败 {failures} 项");
return failures == 0 ? 0 : 1;
