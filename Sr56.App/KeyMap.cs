using Sr56.Core;

namespace Sr56.App;

public enum KeyKind { Brown, Orange, Cream }

/// <summary>One key of the keyboard: position (centre, in photo pixels), labels, help and PC shortcut.</summary>
public sealed record KeyDef(int Code, string Label, string Second, KeyKind Kind, double X, double Y, double Width,
    string Help, string SecondHelp, string Shortcut = "", bool Blue = false);

public static class KeyMap
{
    const double A1 = 95, A2 = 167, A3 = 239, A4 = 310, A5 = 382;   // five-column rows
    const double B1 = 102, B2 = 201, B3 = 299, B4 = 382;            // four-column rows
    const KeyKind Br = KeyKind.Brown, Or = KeyKind.Orange, Cr = KeyKind.Cream;

    public static readonly KeyDef[] Keys =
    [
        new(Op.Second, "2nd", "", Or, A1, 309, 46, "Selects the function printed above the next key", "", "Q"),
        new(Op.Inv, "INV", "", Br, A2, 309, 46, "Inverse of the next function", "", "I"),
        new(Op.Ln, "ln x", "log", Br, A3, 309, 46, "Natural logarithm", "Common logarithm", "N"),
        new(Op.Exp, "eˣ", "10ˣ", Br, A4, 309, 46, "e to the power x", "10 to the power x", "X"),
        new(Op.Clr, "CLR", "", Or, A5, 309, 46, "Clears the display and pending operations", "", "Esc"),

        new(Op.Lrn, "LRN", "f(n)", Br, A1, 369, 46, "Learn mode on/off, for entering a program", "Prefix for the blue functions", "L", true),
        new(Op.Gto, "GTO", "dsz", Br, A2, 369, 46, "Go to location nn", "Decrement R0, go to nn unless it is zero", "G"),
        new(Op.Sin, "sin", "|x|", Br, A3, 369, 46, "Sine (INV: arc sine)", "Absolute value", "U"),
        new(Op.Cos, "cos", "Int", Br, A4, 369, 46, "Cosine (INV: arc cosine)", "Integer part (INV: fraction)", "O"),
        new(Op.Tan, "tan", "1/x", Br, A5, 369, 46, "Tangent (INV: arc tangent)", "Reciprocal", "P"),

        new(Op.Sst, "SST", "bst", Br, A1, 429, 46, "Single step", "Back step (learn mode)", "F10"),
        new(Op.Xt, "x⇄t", "x=t", Br, A2, 429, 46, "Exchanges the display and the T register", "Go to nn if x = t (INV: x ≠ t)", "T"),
        new(Op.Sto, "STO", "CMs", Br, A3, 429, 46, "Stores the display in register n", "Clears registers 0-9", "S"),
        new(Op.Rcl, "RCL", "EXC", Br, A4, 429, 46, "Recalls register n", "Exchanges the display and register n", "R"),
        new(Op.Sum, "SUM", "PROD", Br, A5, 429, 46, "Adds to register n (INV: subtracts)", "Multiplies register n (INV: divides)", "M"),

        new(Op.Rs, "R/S", "NOP", Br, A1, 489, 46, "Runs or stops the program", "No operation", "Space"),
        new(Op.Rst, "RST", "x≥t", Br, A2, 489, 46, "Resets the program to location 00", "Go to nn if x ≥ t (INV: x < t)", "Home"),
        new(Op.Sq, "x²", "√x", Br, A3, 489, 46, "Square", "Square root", "W"),
        new(Op.Ee, "EE", "fix", Br, A4, 489, 46, "Enter exponent (INV: leave scientific notation)", "Shows n decimals (INV or 9: all)", "E"),
        new(Op.Pow, "yˣ", "ˣ√y", Br, A5, 489, 46, "y to the power x", "x-th root of y", "^"),

        new(Op.Ce, "CE", "CP", Or, B1, 550, 58, "Clears the entry, or stops a flashing display", "Clears the program and T", "Backspace"),
        new(Op.Open, "(", "subr", Br, B2, 550, 58, "Open parenthesis", "Calls the subroutine at nn", "("),
        new(Op.Close, ")", "rtn", Br, B3, 550, 58, "Close parenthesis", "Returns from a subroutine", ")"),
        new(Op.Div, "÷", "pause", Or, B4, 550, 46, "Divide", "Shows the display for half a second. Hold during a run to watch every step", "/"),

        new(7, "7", "", Cr, B1, 610, 58, "Digit", "", "7"),
        new(8, "8", "", Cr, B2, 610, 58, "Digit", "", "8"),
        new(9, "9", "", Cr, B3, 610, 58, "Digit", "", "9"),
        new(Op.Mul, "×", "π", Or, B4, 610, 46, "Multiply", "Pi", "*"),

        new(4, "4", "Σ+", Cr, B1, 670, 58, "Digit", "2nd f(n) Σ+: adds a data point", "4", true),
        new(5, "5", "Σ−", Cr, B2, 670, 58, "Digit", "2nd f(n) Σ−: removes a data point", "5", true),
        new(6, "6", "", Cr, B3, 670, 58, "Digit", "", "6"),
        new(Op.Sub, "−", "RAD", Or, B4, 670, 46, "Subtract", "Radian mode (INV: off)", "-"),

        new(1, "1", "Mean", Cr, B1, 730, 58, "Digit", "2nd f(n) Mean: mean of the data", "1", true),
        new(2, "2", "P→R", Cr, B2, 730, 58, "Digit", "2nd f(n) P→R: polar to rectangular", "2", true),
        new(3, "3", "R→P", Cr, B3, 730, 58, "Digit", "2nd f(n) R→P: rectangular to polar", "3", true),
        new(Op.Add, "+", "", Or, B4, 730, 46, "Add", "", "+"),

        new(0, "0", "S. Dev.", Cr, B1, 790, 58, "Digit", "2nd f(n) S. Dev.: standard deviation", "0", true),
        new(Op.Dot, "•", "prt", Cr, B2, 790, 58, "Decimal point", "Prints the display", "."),
        new(Op.Chs, "+/−", "pap", Cr, B3, 790, 58, "Changes the sign", "Advances the paper", "F9"),
        new(Op.Eq, "=", "list", Or, B4, 790, 46, "Completes all pending operations", "Prints the program from here to 99", "Enter"),
    ];

    /// <summary>Finds the key for a typed character; works with any keyboard layout.</summary>
    public static int? FromChar(char c)
    {
        c = c switch { ',' => '.', '÷' or ':' => '/', '×' => '*', _ => char.ToUpperInvariant(c) };
        if (c == ' ') return Op.Rs;
        foreach (var k in Keys)
            if (k.Shortcut.Length == 1 && k.Shortcut[0] == c) return k.Code;
        return null;
    }
}
