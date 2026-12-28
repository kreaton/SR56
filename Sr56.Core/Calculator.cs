namespace Sr56.Core;

/// <summary>
/// The SR-56 itself: registers, algebraic stack, program memory and key handling.
/// It has no timing of its own; while <see cref="Running"/> is true the host calls <see cref="Step"/>.
/// </summary>
public sealed class Calculator
{
    public const int ProgramSize = 100, MaxPending = 7, MaxParens = 9, MaxLevels = 4;

    readonly record struct Pending(int Op, Num Left); // Op.Open marks a parenthesis

    readonly List<Pending> _stack = [];
    readonly Stack<int> _returns = new();
    readonly int[] _program = new int[ProgramSize];
    readonly Num[] _regs = new Num[10];
    readonly bool[] _regError = new bool[10];

    Num _x;
    bool _operand = true;     // false right after an operator: the next one lacks its operand
    bool _fresh = true;       // after CLR the display shows "0" without a decimal point
    bool _inv;
    int _argOp;               // instruction waiting for its digits, or 0
    bool _argInv;
    int _argLeft, _arg;

    // Number being keyed in; null when the display holds a result.
    string? _entry;
    bool _entryNeg, _entryHasExp, _entryInExp, _entryExpNeg;
    int _entryExp;

    public bool Second { get; private set; }
    public bool Inverse => _inv;
    public bool Learn { get; private set; }
    public bool Running { get; private set; }
    public bool Error { get; private set; }
    public bool Scientific { get; private set; }
    public bool Radians { get; private set; }
    /// <summary>The G/D slide switch.</summary>
    public bool Grads { get; set; }
    public int? Fix { get; private set; }
    public int Pc { get; private set; }
    public Num T { get; private set; }
    public int SubroutineLevel => _returns.Count;
    public IReadOnlyList<Num> Registers => _regs;
    public IReadOnlyList<int> Program => _program;
    public Num X
    {
        get
        {
            try { return _entry is null ? _x : EntryValue(); }
            catch (CalcError e) { return e.Shown; }
        }
    }

    /// <summary>A line for the PC-100 printer; an empty line is a paper advance.</summary>
    public event Action<string>? Print;
    /// <summary>The program reached a pause: show the display for half a second.</summary>
    public event Action? Paused;

    // ---------------------------------------------------------------- display

    public DisplayText Display
    {
        get
        {
            if (Learn) return new($"{Pc:00} {_program[Pc]:00}");
            if (_entry is not null)
            {
                var m = _entry.StartsWith('.') && _entry.Length <= 10 ? "0" + _entry : _entry;
                return new((_entryNeg ? "-" : "") + m,
                    _entryHasExp ? (_entryExpNeg ? "-" : " ") + _entryExp.ToString("00") : "");
            }
            return _fresh && _x.IsZero && Fix is null ? new("0") : Formatter.Format(_x, Scientific, Fix);
        }
    }

    // --------------------------------------------------------------- keyboard

    /// <summary>
    /// Handles a key by its position: the code of its first function, or
    /// <see cref="Op.Second"/>, <see cref="Op.Lrn"/> or <see cref="Op.Sst"/>.
    /// </summary>
    public void Press(int key)
    {
        if (Running)
        {
            if (key == Op.Rs) Running = false;
            return;
        }
        if (key == Op.Second) { Second = !Second; return; }

        int code = Second ? SecondOf(key) : key;
        // INV may come between 2nd and its key, so 2nd stays on.
        if (code != Op.Inv2) Second = false;

        if (code == Op.Lrn) { Learn = !Learn; ClearPrefixes(); return; }
        if (Learn)
        {
            if (code == Op.Sst) Pc = Math.Min(Pc + 1, ProgramSize - 1);
            else if (code == Op.Bst) Pc = Math.Max(Pc - 1, 0);
            else
            {
                _program[Pc++] = code;
                if (Pc == ProgramSize) { Pc = 0; Learn = false; }
            }
            return;
        }
        switch (code)
        {
            case Op.Bst: return;
            case Op.Sst: ExecuteNext(); return;
            case Op.Rs: ClearPrefixes(); Commit(); Running = true; return;
            default: Execute(code, fromProgram: false); return;
        }
    }

    static int SecondOf(int key) => key switch
    {
        Op.Lrn => Op.Fn,
        Op.Sst => Op.Bst,
        >= 0 and <= 9 => key,                   // 2nd has no effect on a digit
        _ => key / 10 * 10 + (key % 10 + 5) % 10,
    };

    // ---------------------------------------------------------------- program

    /// <summary>Executes one program location. Does nothing unless a program is running.</summary>
    public void Step()
    {
        if (Running) ExecuteNext();
    }

    void ExecuteNext()
    {
        int code = _program[Pc++];
        Execute(code, fromProgram: true);
        if (Pc >= ProgramSize)
        {
            Pc = 0;
            if (Running) Fail(X);
        }
    }

    public void LoadProgram(IReadOnlyList<int> steps)
    {
        ClearProgram();
        for (int i = 0; i < ProgramSize; i++) _program[i] = i < steps.Count ? steps[i] : 0;
    }

    void ClearProgram()
    {
        Array.Clear(_program);
        _returns.Clear();
        ClearPrefixes();
        T = Num.Zero;
        Pc = 0;
        Running = Learn = Second = false;
    }

    // -------------------------------------------------------------- execution

    void Execute(int code, bool fromProgram)
    {
        if (code == Op.Nop) return;             // leaves even a waiting INV alone
        try
        {
            if (_argOp != 0)
            {
                if (code <= 9) { TakeArgument(code, fromProgram); return; }
                _argOp = 0;
                Fail(X);                        // the instruction lacks its digits
                if (fromProgram) return;
            }
            bool inv = _inv;
            _inv = false;
            Dispatch(code, inv, fromProgram);
        }
        catch (CalcError e)
        {
            SetX(e.Shown);
            Fail(e.Shown);
        }
    }

    void Dispatch(int code, bool inv, bool fromProgram)
    {
        switch (code)
        {
            case Op.Inv or Op.Inv2: _inv = !inv; return;

            case <= 9 or Op.Dot: EnterDigit(code); return;
            case Op.Chs: ChangeSign(); return;
            case Op.Ee: if (inv) { Commit(); Scientific = false; } else EnterExponent(); return;
            case Op.Ce: ClearEntry(); return;
            case Op.Clr or Op.Clr2:
                ClearEntryState();
                _stack.Clear();
                _x = Num.Zero;
                Error = Scientific = false;
                _operand = _fresh = true;
                return;
        }

        // Everything below ends number entry.
        Commit();
        var x = _x;
        switch (code)
        {
            case Op.Add or Op.Sub or Op.Mul or Op.Div or Op.Pow or Op.Root: Operator(code); break;
            case Op.Open:
                if (_stack.Count(p => p.Op == Op.Open) == MaxParens) Fail(x);
                else _stack.Add(new(Op.Open, default));
                break;
            case Op.Close:
                if (!_operand) { Fail(x); break; }
                Reduce(0);
                if (_stack.Count > 0) _stack.RemoveAt(_stack.Count - 1);
                break;
            case Op.Eq: Equals(); break;

            case Op.Pi: SetX(Num.Pi); break;
            case Op.Sq: SetX(x * x); break;
            case Op.Sqrt: SetX(Num.From(Math.Sqrt(x.Abs().ToDouble())), x.Sign < 0); break;
            case Op.Recip: SetX(Num.One / x); break;
            case Op.Abs: SetX(x.Abs()); break;
            case Op.Int: SetX(inv ? x - x.Int() : x.Int()); break;
            case Op.Ln: SetX(Num.From(Math.Log(x.Abs().ToDouble())), x.Sign < 0); break;
            case Op.Log: SetX(Num.From(Math.Log10(x.Abs().ToDouble())), x.Sign < 0); break;
            case Op.Exp: SetX(Power(Math.E, x)); break;
            case Op.Ten: SetX(Power(10, x)); break;
            case Op.Sin or Op.Cos or Op.Tan:
                if (!inv) SetX(Trig(code, x));
                else if (code != Op.Tan && x.Abs().CompareTo(Num.One) > 0) Fail(x);
                else
                {
                    double d = x.ToDouble();
                    SetX(FromRadians(code switch { Op.Sin => Math.Asin(d), Op.Cos => Math.Acos(d), _ => Math.Atan(d) }));
                }
                break;
            case Op.Rad: Radians = !inv; break;

            case Op.Xt: (var t, T) = (T, x); SetX(t); break;
            case Op.Cms:
                Array.Clear(_regs);
                Array.Clear(_regError);
                break;
            case Op.Fix when inv: Fix = null; break;
            case Op.Sto or Op.Rcl or Op.Sum or Op.Prod or Op.Exc or Op.Fix or Op.Fn: Await(code, inv, 1); break;
            case Op.Gto or Op.Subr or Op.XeqT or Op.XgeT or Op.Dsz: Await(code, inv, 2); break;

            case Op.Cp: if (fromProgram) T = Num.Zero; else ClearProgram(); break;
            case Op.Rst: Pc = 0; _returns.Clear(); break;
            case Op.Rs: Running = false; break;
            case Op.Rtn:
                if (_returns.TryPop(out int back)) Pc = back;
                else Running = false;           // nothing to return to
                break;
            case Op.Pause: if (Running) Paused?.Invoke(); break;

            case Op.Prt: Print?.Invoke(Display + (Error ? " ?" : "")); break;
            case Op.Pap: Print?.Invoke(""); break;
            case Op.List:
                if (!fromProgram)
                    for (int i = Pc; i < ProgramSize; i++) Print?.Invoke($"{i:00}  {_program[i]:00}");
                break;
        }
    }

    void Await(int code, bool inv, int digits) => (_argOp, _argInv, _argLeft, _arg) = (code, inv, digits, 0);

    void TakeArgument(int digit, bool fromProgram)
    {
        _arg = _arg * 10 + digit;
        if (--_argLeft > 0) return;
        int n = _arg, code = _argOp;
        bool inv = _argInv;
        _argOp = 0;
        var x = _x;
        switch (code)
        {
            case Op.Sto: _regs[n] = x; _regError[n] = false; _operand = true; break;
            case Op.Rcl: SetX(_regs[n], _regError[n]); break;
            case Op.Exc:
                bool bad = _regError[n];
                (var old, _regs[n], _regError[n]) = (_regs[n], x, false);
                SetX(old, bad);
                break;
            case Op.Sum: Accumulate(n, () => inv ? _regs[n] - x : _regs[n] + x); break;
            case Op.Prod: Accumulate(n, () => inv ? _regs[n] / x : _regs[n] * x); break;
            case Op.Fix: Fix = n == 9 ? null : n; break;
            case Op.Fn: SpecialFunction(n); break;

            case Op.Gto: Pc = n; break;
            case Op.Subr:
                if (_returns.Count == MaxLevels) { Fail(x); break; }
                _returns.Push(Pc);
                Pc = n;
                break;
            case Op.XeqT: if (x.CompareTo(T) == 0 != inv) Pc = n; break;
            case Op.XgeT: if (x.CompareTo(T) >= 0 != inv) Pc = n; break;
            case Op.Dsz:
                var r = _regs[0];
                r = r.Abs().CompareTo(Num.One) <= 0 ? Num.Zero : r - r.Sign;
                _regs[0] = r;
                if (!r.IsZero != inv) Pc = n;
                break;
        }
    }

    // Overflow in a register is flagged there and flashes again on recall, as in Appendix B.
    void Accumulate(int n, Func<Num> compute)
    {
        _operand = true;
        try { _regs[n] = compute(); _regError[n] = false; }
        catch (CalcError e) { _regs[n] = e.Shown; _regError[n] = true; Fail(_x); }
    }

    void SpecialFunction(int n)
    {
        // The built-in routines occupy one subroutine level.
        if (_returns.Count == MaxLevels || n > 5) { Fail(_x); return; }
        var x = _x;
        switch (n)
        {
            case 0:                             // S. Dev., N-1 weighting
                Finish();
                var variance = (_regs[6] - _regs[5] * _regs[5] / _regs[7]) / (_regs[7] - Num.One);
                SetX(Num.From(Math.Sqrt(variance.Abs().ToDouble())), variance.Sign < 0);
                break;
            case 1:                             // Mean
                Finish();
                SetX(_regs[5] / _regs[7]);
                break;
            case 2:                             // P->R: r in T, angle in display
                Store(T * Trig(Op.Sin, x), T * Trig(Op.Cos, x));
                break;
            case 3:                             // R->P: x in T, y in display
                double px = T.ToDouble(), py = x.ToDouble();
                double angle = px == 0 ? Math.Sign(py) * Math.PI / 2 : Math.Atan(py / px) + (px < 0 ? Math.PI : 0);
                Store(FromRadians(angle), Num.From(Hypot(px, py)));
                break;
            case 4 or 5:
                Finish();
                var sq = x * x;
                _regs[5] = n == 4 ? _regs[5] + x : _regs[5] - x;
                _regs[6] = n == 4 ? _regs[6] + sq : _regs[6] - sq;
                _regs[7] = n == 4 ? _regs[7] + Num.One : _regs[7] - Num.One;
                SetX(_regs[7]);
                break;
        }

        void Store(Num shown, Num other)
        {
            (_regs[8], _regs[9], T) = (shown, other, other);
            _regError[8] = _regError[9] = false;
            SetX(shown);
        }
        // These functions use "=" internally, which ends any pending operation.
        void Finish() => _stack.Clear();
    }

    static double Hypot(double a, double b)
    {
        double m = Math.Max(Math.Abs(a), Math.Abs(b));
        return m == 0 ? 0 : m * Math.Sqrt(a / m * (a / m) + b / m * (b / m));
    }

    // ------------------------------------------------------ algebraic hierarchy

    static int Priority(int op) => op switch
    {
        Op.Pow or Op.Root => 3,
        Op.Mul or Op.Div => 2,
        _ => 1,
    };

    void Operator(int op)
    {
        if (!_operand) { Fail(_x); return; }
        Reduce(Priority(op));
        if (_stack.Count(p => p.Op != Op.Open) == MaxPending) { Fail(_x); return; }
        _stack.Add(new(op, _x.Round(12)));      // pending operands keep 12 digits
        _operand = false;
    }

    void Equals()
    {
        if (!_operand)
        {
            _stack.Clear();
            Fail(_x);
            _operand = true;
            return;
        }
        while (_stack.Count > 0)
        {
            Reduce(0);
            if (_stack.Count > 0) _stack.RemoveAt(_stack.Count - 1);
        }
    }

    // Completes operations of at least this priority, back to the nearest open parenthesis.
    void Reduce(int priority)
    {
        while (_stack.Count > 0 && _stack[^1] is var top && top.Op != Op.Open && Priority(top.Op) >= priority)
        {
            _stack.RemoveAt(_stack.Count - 1);
            Num a = top.Left, b = _x;
            switch (top.Op)
            {
                case Op.Add: SetX(a + b); break;
                case Op.Sub: SetX(a - b); break;
                case Op.Mul: SetX(a * b); break;
                case Op.Div: SetX(a / b); break;
                case Op.Pow: SetX(a.IsZero ? (b.IsZero ? Num.One : Num.Zero) : Power(a.Abs().ToDouble(), b), a.Sign < 0); break;
                case Op.Root:
                    if (a.IsZero) SetX(b.IsZero ? Num.One : Num.Zero, b.IsZero);
                    else SetX(Num.From(Math.Pow(a.Abs().ToDouble(), (Num.One / b).ToDouble())), a.Sign < 0);
                    break;
            }
        }
    }

    // -------------------------------------------------------------- functions

    static Num Power(double y, Num x)
    {
        double r = Math.Pow(y, x.ToDouble());
        if (r == 0) throw new CalcError(Num.Min);
        return Num.From(r);
    }

    Num QuarterTurn => Grads ? 100 : 90;

    Num FromRadians(double a)
    {
        var r = Num.From(a);
        return Radians ? r : Num.From(a / (Math.PI / 2) * QuarterTurn.ToDouble());
    }

    Num Trig(int fn, Num angle)
    {
        double a;
        int quadrant = 0;
        if (Radians) a = angle.ToDouble();
        else
        {
            // Reduce in decimal so that multiples of 90 degrees come out exact.
            var q = angle / QuarterTurn;
            if (q.Exp >= 12) (a, quadrant) = (0, 0); // too large: taken as angle zero
            else
            {
                var whole = q.Int();
                quadrant = (int)(((whole.ToDouble() % 4) + 4) % 4);
                a = (angle - whole * QuarterTurn).ToDouble() / QuarterTurn.ToDouble() * (Math.PI / 2);
            }
        }
        double s = Math.Sin(a), c = Math.Cos(a);
        (s, c) = quadrant switch { 1 => (c, -s), 2 => (-s, -c), 3 => (-c, s), _ => (s, c) };
        if (fn == Op.Tan)
        {
            if (c == 0) throw new CalcError(s < 0 ? -Num.Max : Num.Max);
            return Num.From(s / c);
        }
        return Num.From(fn == Op.Sin ? s : c);
    }

    // ----------------------------------------------------------- number entry

    void EnterDigit(int key)
    {
        if (_entry is null) { ClearEntryState(); _entry = ""; }
        _operand = true;
        if (key == Op.Dot)
        {
            _entryInExp = false;
            if (!_entry.Contains('.')) _entry = (_entry is "" or "0" ? "" : _entry) + ".";
        }
        else if (_entryInExp) _entryExp = _entryExp % 10 * 10 + key;
        else if (_entry == "0") _entry = key.ToString();
        else if (_entry.Count(char.IsAsciiDigit) < 10) _entry += (char)('0' + key);
    }

    void EnterExponent()
    {
        _operand = true;
        Scientific = true;
        if (_entry is null)
        {
            // The displayed, rounded mantissa becomes the number from here on.
            var shown = Formatter.Format(_x, true, Fix);
            ClearEntryState();
            _entryNeg = shown.Mantissa.StartsWith('-');
            _entry = shown.Mantissa.TrimStart('-');
            _entryExpNeg = shown.Exponent[0] == '-';
            _entryExp = int.Parse(shown.Exponent[1..]);
        }
        _entryHasExp = _entryInExp = true;
    }

    void ChangeSign()
    {
        _operand = true;
        if (_entry is null) _x = -_x;
        else if (_entryInExp) _entryExpNeg = !_entryExpNeg;
        else _entryNeg = !_entryNeg;
    }

    void ClearEntry()
    {
        _operand = true;
        if (Error) { Commit(); Error = false; }
        else if (_entry is not null)
        {
            ClearEntryState();
            _x = Num.Zero;
            _fresh = true;
        }
    }

    Num EntryValue()
    {
        var digits = _entry!.Replace(".", "");
        int dot = _entry.IndexOf('.');
        int places = dot < 0 ? 0 : _entry.Length - dot - 1;
        long m = digits.Length == 0 ? 0 : long.Parse(digits);
        return Num.Make(_entryNeg ? -m : m, (_entryExpNeg ? -_entryExp : _entryExp) - places);
    }

    // Turns the number being keyed in into the display register value.
    void Commit()
    {
        if (_entry is null) return;
        try { _x = EntryValue(); }
        catch (CalcError e)
        {
            ClearEntryState();
            Fail(e.Shown);
            return;
        }
        ClearEntryState();
    }

    void ClearEntryState()
    {
        _entry = null;
        _entryNeg = _entryHasExp = _entryInExp = _entryExpNeg = false;
        _entryExp = 0;
        _fresh = false;
    }

    void ClearPrefixes() { _inv = false; _argOp = 0; }

    void SetX(Num v, bool error = false)
    {
        ClearEntryState();
        _x = v;
        _operand = true;
        if (error) Fail(v);
    }

    void Fail(Num shown)
    {
        Commit();
        _x = shown;
        Error = true;
        Running = false;
        ClearPrefixes();
    }
}
