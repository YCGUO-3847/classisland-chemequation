namespace ChemEquation.Services;

/// <summary>
/// 常见物质的聚集状态判断，用于校验 ↑（气体）与 ↓（沉淀）标记。
/// 只收录中学化学里约定俗成的常见气体与不溶固体，判断偏保守：
/// 拿不准的物质一律当作「不是气体 / 不是固体」，避免误报。
/// </summary>
public static class States
{
    /// <summary>
    /// 常见气体。刻意不含 HCl、NH3、H2S —— 它们在溶液反应里通常写作溶液。
    /// </summary>
    public static readonly HashSet<string> Gases = new(StringComparer.Ordinal)
    {
        "H2", "O2", "N2", "F2", "Cl2", "O3",
        "CO", "CO2", "SO2", "SO3", "NO", "NO2", "N2O",
        "CH4", "C2H4", "C2H2"
    };

    /// <summary>
    /// 常见不溶（难溶）固体：碱、盐、氧化物以及固态单质。
    /// </summary>
    public static readonly HashSet<string> Solids = new(StringComparer.Ordinal)
    {
        "CaCO3", "BaCO3", "MgCO3", "Ag2CO3",
        "BaSO4", "CaSO4", "Ag2SO4", "PbSO4",
        "AgCl", "AgBr", "AgI", "BaSO3",
        "Cu(OH)2", "Fe(OH)3", "Fe(OH)2", "Al(OH)3", "Mg(OH)2", "Zn(OH)2",
        "SiO2", "CaO", "MgO", "CuO", "Fe2O3", "FeO", "Fe3O4", "Al2O3", "ZnO", "MnO2",
        "C", "S", "P", "Si", "I2"
    };

    public static bool IsGas(string formula) => Gases.Contains(Normalize(formula));

    public static bool IsSolid(string formula)
    {
        var normalized = Normalize(formula);
        if (Solids.Contains(normalized))
        {
            return true;
        }

        // 单质金属在常温下都是固体。
        return PeriodicTable.Symbols.Contains(normalized) && PeriodicTable.IsMetal(normalized);
    }

    private static string Normalize(string formula) =>
        (formula ?? "").Trim().Replace(" ", "");
}
