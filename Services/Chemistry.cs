using System.Text;

namespace ChemEquation.Services;

/// <summary>
/// 一个方程式中的一项：括号内的系数 + 横线上的化学式（可带 ↑ / ↓）。
/// </summary>
public sealed class TermInput
{
    public string Coefficient { get; set; } = "";
    public string Formula { get; set; } = "";

    public bool IsEmpty => string.IsNullOrWhiteSpace(Coefficient) && string.IsNullOrWhiteSpace(Formula);
}

/// <summary>
/// 校验结果。
/// </summary>
public sealed record CheckResult(bool Ok, string Message);

/// <summary>
/// 化学式解析、书写顺序检查与方程式配平校验。
/// </summary>
public static class Chemistry
{
    private sealed record ParsedTerm(int Coefficient, string Formula, string Mark, Dictionary<string, int> Atoms);

    /// <summary>
    /// 解析化学式（如 Ca(OH)2、Fe2(SO4)3），返回各元素原子个数。不包含 ↑ / ↓ 标记。
    /// </summary>
    public static bool TryParseFormula(string text, out Dictionary<string, int> atoms, out string error)
    {
        atoms = new Dictionary<string, int>(StringComparer.Ordinal);
        error = "";
        if (string.IsNullOrWhiteSpace(text))
        {
            error = "化学式为空白";
            return false;
        }

        var s = text.Trim();
        var i = 0;
        if (!TryParseSequence(s, ref i, out var parsed, out error))
        {
            return false;
        }

        if (i < s.Length)
        {
            error = $"多余的右括号（第 {i + 1} 个字符）";
            return false;
        }

        atoms = parsed;
        return true;
    }

    /// <summary>
    /// 检查化学式的书写顺序：金属在左、非金属在右；非金属之间按非金属性由弱到强；
    /// 括号基团按酸根（阴离子）处理，不能出现在金属左侧。
    /// 氢的位置在中学习惯里两种写法都存在（HCl 与 CH4），因此不强制。
    /// </summary>
    public static bool TryCheckOrder(string formula, out string error)
    {
        error = "";
        var blocks = new List<(bool IsGroup, string Symbol, string Text)>();
        for (var i = 0; i < formula.Length;)
        {
            var c = formula[i];
            if (c is '(' or '[')
            {
                var close = c == '(' ? ')' : ']';
                var start = i;
                var depth = 0;
                var j = i;
                for (; j < formula.Length; j++)
                {
                    if (formula[j] == c) depth++;
                    else if (formula[j] == close)
                    {
                        depth--;
                        if (depth == 0)
                        {
                            j++;
                            break;
                        }
                    }
                }

                if (depth != 0)
                {
                    // 括号不配对交给主解析器报错。
                    return true;
                }

                blocks.Add((true, "", formula[start..j]));
                i = j;
                while (i < formula.Length && char.IsDigit(formula[i])) i++;
                continue;
            }

            if (char.IsUpper(c))
            {
                var start = i;
                i++;
                while (i < formula.Length && char.IsLower(formula[i])) i++;
                blocks.Add((false, formula[start..i], formula[start..i]));
                while (i < formula.Length && char.IsDigit(formula[i])) i++;
                continue;
            }

            i++;
        }

        string? firstNonmetal = null;
        string? previousNonmetal = null;
        string? firstGroup = null;

        foreach (var block in blocks)
        {
            if (block.IsGroup)
            {
                firstGroup ??= block.Text;
                continue;
            }

            var symbol = block.Symbol;
            if (PeriodicTable.IsMetal(symbol))
            {
                if (firstNonmetal is not null)
                {
                    error = $"化学式书写顺序有误：金属元素 {symbol} 应写在非金属元素 {firstNonmetal} 的左侧";
                    return false;
                }

                if (firstGroup is not null)
                {
                    error = $"化学式书写顺序有误：金属元素 {symbol} 应写在酸根 {firstGroup} 的左侧";
                    return false;
                }

                continue;
            }

            firstNonmetal ??= symbol;

            if (symbol != "H" && previousNonmetal is not null && previousNonmetal != "H")
            {
                var previous = PeriodicTable.Electronegativity.GetValueOrDefault(previousNonmetal, 0);
                var current = PeriodicTable.Electronegativity.GetValueOrDefault(symbol, 0);
                if (previous > current && current > 0)
                {
                    error = $"化学式书写顺序有误：{symbol} 的非金属性弱于 {previousNonmetal}，应把 {symbol} 写在 {previousNonmetal} 的左侧";
                    return false;
                }
            }

            if (symbol != "H")
            {
                previousNonmetal = symbol;
            }
        }

        return true;
    }

    private static bool TryParseSequence(string s, ref int i, out Dictionary<string, int> atoms, out string error)
    {
        atoms = new Dictionary<string, int>(StringComparer.Ordinal);
        error = "";

        while (i < s.Length && s[i] != ')' && s[i] != ']')
        {
            var c = s[i];

            if (char.IsUpper(c))
            {
                var start = i;
                i++;
                while (i < s.Length && char.IsLower(s[i]))
                {
                    i++;
                }

                var symbol = s[start..i];
                if (!PeriodicTable.Symbols.Contains(symbol))
                {
                    error = $"未知元素符号“{symbol}”（第 {start + 1} 个字符）";
                    return false;
                }

                var count = ReadNumber(s, ref i);
                atoms[symbol] = atoms.GetValueOrDefault(symbol) + count;
                continue;
            }

            if (c is '(' or '[')
            {
                var openPos = i;
                var close = c == '(' ? ')' : ']';
                i++;

                if (!TryParseSequence(s, ref i, out var inner, out error))
                {
                    return false;
                }

                if (i >= s.Length || s[i] != close)
                {
                    error = $"括号不匹配：第 {openPos + 1} 个字符的“{c}”没有对应的“{close}”";
                    return false;
                }

                i++;
                var times = ReadNumber(s, ref i);
                foreach (var (key, value) in inner)
                {
                    atoms[key] = atoms.GetValueOrDefault(key) + value * times;
                }

                continue;
            }

            if (char.IsDigit(c))
            {
                error = $"化学式中不应出现数字“{c}”（第 {i + 1} 个字符），系数请填在括号内";
                return false;
            }

            if (c is ' ' or '\t')
            {
                i++;
                continue;
            }

            error = $"化学式中有无法识别的字符“{c}”（第 {i + 1} 个字符）";
            return false;
        }

        return true;
    }

    private static int ReadNumber(string s, ref int i)
    {
        var start = i;
        while (i < s.Length && char.IsDigit(s[i]))
        {
            i++;
        }

        if (start == i)
        {
            return 1;
        }

        var text = s[start..i];
        return int.TryParse(text, out var value) && value > 0 ? value : 1;
    }

    /// <summary>
    /// 拆出化学式末尾的 ↑ / ↓ 标记。
    /// </summary>
    private static bool TrySplitMark(string raw, out string formula, out string mark, out string error)
    {
        formula = (raw ?? "").Trim();
        mark = "";
        error = "";

        if (formula.Length == 0)
        {
            return true;
        }

        var last = formula[^1];
        if (last is '↑' or '↓')
        {
            mark = last.ToString();
            formula = formula[..^1].TrimEnd();
            if (formula.Length == 0)
            {
                error = "只有 ↑ / ↓ 标记，缺少化学式";
                return false;
            }
        }

        if (formula.Contains('↑') || formula.Contains('↓'))
        {
            error = "↑ / ↓ 只能写在化学式的末尾";
            return false;
        }

        return true;
    }

    /// <summary>
    /// 校验一条方程式：系数合法、化学式合法且书写顺序正确、左右两边原子数守恒。
    /// </summary>
    public static CheckResult Check(IReadOnlyList<TermInput> left, IReadOnlyList<TermInput> right)
    {
        if (!ParseSide(left, "反应物", isProduct: false, out var leftTerms, out var error))
        {
            return new CheckResult(false, error);
        }

        if (!ParseSide(right, "生成物", isProduct: true, out var rightTerms, out error))
        {
            return new CheckResult(false, error);
        }

        if (leftTerms.Count == 0 || rightTerms.Count == 0)
        {
            return new CheckResult(false, "反应物或生成物为空");
        }

        var stateError = CheckMarks(leftTerms, rightTerms);
        if (stateError is not null)
        {
            return new CheckResult(false, stateError);
        }

        var leftCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var rightCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var term in leftTerms)
        {
            foreach (var (element, count) in term.Atoms)
            {
                leftCounts[element] = leftCounts.GetValueOrDefault(element) + count * term.Coefficient;
            }
        }

        foreach (var term in rightTerms)
        {
            foreach (var (element, count) in term.Atoms)
            {
                rightCounts[element] = rightCounts.GetValueOrDefault(element) + count * term.Coefficient;
            }
        }

        var keys = leftCounts.Keys.Union(rightCounts.Keys, StringComparer.Ordinal).ToArray();
        Array.Sort(keys, StringComparer.Ordinal);
        var diffs = new List<string>();
        foreach (var key in keys)
        {
            var l = leftCounts.GetValueOrDefault(key);
            var r = rightCounts.GetValueOrDefault(key);
            if (l != r)
            {
                diffs.Add($"{key}：左 {l} / 右 {r}");
            }
        }

        if (diffs.Count == 0)
        {
            return new CheckResult(true, "✓ 已配平");
        }

        var sb = new StringBuilder("✗ 未配平（");
        sb.AppendJoin("，", diffs);
        sb.Append('）');
        return new CheckResult(false, sb.ToString());
    }

    /// <summary>
    /// 校验 ↑ / ↓ 的语义：只能标在生成物上，且反应物中不能已有同类状态的物质。
    /// </summary>
    private static string? CheckMarks(List<ParsedTerm> leftTerms, List<ParsedTerm> rightTerms)
    {
        foreach (var term in rightTerms)
        {
            if (term.Mark.Length == 0)
            {
                continue;
            }

            if (term.Mark == "↑")
            {
                var gas = leftTerms.FirstOrDefault(x => States.IsGas(x.Formula));
                if (gas is not null)
                {
                    return $"生成物 {term.Formula} 标了 ↑，但反应物中已有气体 {gas.Formula}";
                }
            }
            else
            {
                var solid = leftTerms.FirstOrDefault(x => States.IsSolid(x.Formula));
                if (solid is not null)
                {
                    return $"生成物 {term.Formula} 标了 ↓，但反应物中已有固体 {solid.Formula}";
                }
            }
        }

        return null;
    }

    private static bool ParseSide(IReadOnlyList<TermInput> terms, string sideName, bool isProduct,
        out List<ParsedTerm> parsed, out string error)
    {
        parsed = [];
        error = "";

        for (var index = 0; index < terms.Count; index++)
        {
            var term = terms[index];
            var label = $"{sideName}第 {index + 1} 项";

            if (string.IsNullOrWhiteSpace(term.Formula))
            {
                error = $"{label}的化学式为空";
                return false;
            }

            var coefficientText = term.Coefficient?.Trim() ?? "";
            var coefficient = 1;
            if (coefficientText.Length > 0)
            {
                if (!int.TryParse(coefficientText, out coefficient) || coefficient <= 0)
                {
                    error = $"{label}的系数“{coefficientText}”不是正整数";
                    return false;
                }
            }

            if (!TrySplitMark(term.Formula, out var formula, out var mark, out var markError))
            {
                error = $"{label}：{markError}";
                return false;
            }

            if (mark.Length > 0 && !isProduct)
            {
                error = $"{label}带有 {mark} 标记：气体（↑）与沉淀（↓）符号只能标在生成物一侧";
                return false;
            }

            if (!TryParseFormula(formula, out var atoms, out var formulaError))
            {
                error = $"{label}的化学式有误：{formulaError}";
                return false;
            }

            if (!TryCheckOrder(formula, out var orderError))
            {
                error = $"{label}的{orderError}";
                return false;
            }

            parsed.Add(new ParsedTerm(coefficient, formula, mark, atoms));
        }

        return true;
    }
}
