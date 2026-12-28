namespace Sr56.Core;

/// <summary>The two-digit instruction codes from Tables 3 and 4 of the owner's manual.</summary>
public static class Op
{
    public const int Clr2 = 10, Inv = 12, Ln = 13, Exp = 14, Clr = 15, Inv2 = 17, Log = 18, Ten = 19,
        Recip = 20, Gto = 22, Sin = 23, Cos = 24, Tan = 25, Fn = 26, Dsz = 27, Abs = 28, Int = 29,
        Prod = 30, Xt = 32, Sto = 33, Rcl = 34, Sum = 35, XeqT = 37, Cms = 38, Exc = 39,
        Root = 40, Rs = 41, Rst = 42, Sq = 43, Ee = 44, Pow = 45, Nop = 46, XgeT = 47, Sqrt = 48, Fix = 49,
        Ce = 51, Open = 52, Close = 53, Div = 54, Cp = 56, Subr = 57, Rtn = 58, Pause = 59,
        Mul = 64, Pi = 69, Sub = 74, Rad = 79, Add = 84, Add2 = 89,
        Dot = 92, Chs = 93, Eq = 94, Prt = 97, Pap = 98, List = 99;

    // Keys that are never stored in a program.
    public const int Second = -1, Lrn = -2, Sst = -3, Bst = -4;

    /// <summary>Names used in listings and program files; * marks a 2nd function, as in the manual.</summary>
    public static readonly IReadOnlyDictionary<int, string> Names = new Dictionary<int, string>
    {
        [0] = "0", [1] = "1", [2] = "2", [3] = "3", [4] = "4", [5] = "5", [6] = "6", [7] = "7", [8] = "8", [9] = "9",
        [Clr2] = "*CLR", [Inv] = "INV", [Ln] = "lnx", [Exp] = "e^x", [Clr] = "CLR", [Inv2] = "*INV", [Log] = "*log", [Ten] = "*10^x",
        [Recip] = "*1/x", [Gto] = "GTO", [Sin] = "sin", [Cos] = "cos", [Tan] = "tan", [Fn] = "*f(n)", [Dsz] = "*dsz", [Abs] = "*|x|", [Int] = "*Int",
        [Prod] = "*PROD", [Xt] = "x<>t", [Sto] = "STO", [Rcl] = "RCL", [Sum] = "SUM", [XeqT] = "*x=t", [Cms] = "*CMs", [Exc] = "*EXC",
        [Root] = "*xrooty", [Rs] = "R/S", [Rst] = "RST", [Sq] = "x^2", [Ee] = "EE", [Pow] = "y^x", [Nop] = "*NOP", [XgeT] = "*x>=t", [Sqrt] = "*sqrt", [Fix] = "*fix",
        [Ce] = "CE", [Open] = "(", [Close] = ")", [Div] = "/", [Cp] = "*CP", [Subr] = "*subr", [Rtn] = "*rtn", [Pause] = "*pause",
        [Mul] = "x", [Pi] = "*pi", [Sub] = "-", [Rad] = "*RAD", [Add] = "+", [Add2] = "*+",
        [Dot] = ".", [Chs] = "+/-", [Eq] = "=", [Prt] = "*prt", [Pap] = "*pap", [List] = "*list",
    };

    static readonly Dictionary<string, int> ByName = BuildNames();

    static Dictionary<string, int> BuildNames()
    {
        var d = Names.ToDictionary(p => p.Value, p => p.Key, StringComparer.OrdinalIgnoreCase);
        foreach (var (alias, code) in new[]
        {
            ("×", Mul), ("*", Mul), ("÷", Div), ("−", Sub), ("x²", Sq), ("*√x", Sqrt), ("*π", Pi), ("*x≥t", XgeT),
            ("x⇄t", Xt), ("*x√y", Root), ("ln", Ln), ("yx", Pow), ("*rad", Rad), ("*abs", Abs),
        })
            d[alias] = code;
        return d;
    }

    public static bool TryParse(string name, out int code) => ByName.TryGetValue(name, out code);
}
