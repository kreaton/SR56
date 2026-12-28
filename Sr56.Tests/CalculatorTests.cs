using Sr56.Core;

namespace Sr56.Tests;

public class CalculatorTests
{
    readonly Calculator _c = new();

    // Presses keys by name. "*name" presses 2nd first; a number is keyed in digit by digit.
    void Keys(string keys)
    {
        foreach (var k in keys.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (k is "2nd") _c.Press(Op.Second);
            else if (k is "LRN") _c.Press(Op.Lrn);
            else if (k is "SST") _c.Press(Op.Sst);
            else if (k is "*bst") { _c.Press(Op.Second); _c.Press(Op.Sst); }
            else if (k is "*f(n)") { _c.Press(Op.Second); _c.Press(Op.Lrn); }
            else if (k.All(ch => char.IsAsciiDigit(ch) || ch == '.'))
                foreach (var ch in k) _c.Press(ch == '.' ? Op.Dot : ch - '0');
            else
            {
                Assert.True(Op.TryParse(k, out int code), k);
                if (k.StartsWith('*') && k != "*")
                {
                    _c.Press(Op.Second);
                    code = code / 10 * 10 + (code % 10 + 5) % 10;
                }
                _c.Press(code);
            }
        }
    }

    void Run(int limit = 100_000)
    {
        while (_c.Running && limit-- > 0) _c.Step();
        Assert.False(_c.Running, "the program did not stop");
    }

    void Check(string keys, string display, bool error = false)
    {
        Keys(keys);
        Run();
        Assert.Equal(display, _c.Display.ToString());
        Assert.Equal(error, _c.Error);
    }

    // The examples and displays below are worked examples from the SR-56 Owner's Manual (page).
    [Theory]
    [InlineData("25 + 15 - 30 =", "10.")]                                         // 3
    [InlineData("( ( 3 x 4 ) + ( 5 x 7 tan ) ) / 9 y^x 3 =", ".0173030491")]      // 3
    [InlineData("671.8409236", "671.8409236")]                                    // 8
    [InlineData("1019", "1019")]                                                  // 9
    [InlineData("1019 +", "1019.")]
    [InlineData(".04077", "0.04077")]
    [InlineData("1019.04077 +/-", "-1019.04077")]
    [InlineData("12345678901", "1234567890")]
    [InlineData("*pi", "3.141592654")]                                            // 10
    [InlineData("6.025 EE", "6.025 00")]                                          // 11
    [InlineData("6025 EE 20", "6025 20")]
    [InlineData("6025 EE 20 +", "6.025 23")]
    [InlineData("4.818 +/- EE 10 +/-", "-4.818-10")]                              // 12
    [InlineData("4.818 +/- EE 10 +/- . +/-", "4.818-10")]
    [InlineData("2 EE 3 x 2 EE 6 =", "4. 09")]                                    // 13
    [InlineData("2 EE 3 x 2 EE 6 = EE 1", "4. 91")]
    [InlineData("2 EE 3 x 2 EE 6 = EE 12", "4. 12")]
    [InlineData("*pi - *pi EE =", "-4.1-10")]
    [InlineData("3 + 0 - 2 =", "1.")]                                             // 15
    [InlineData("1 / 3 =", ".3333333333")]                                        // 17
    [InlineData("100 / 3 =", "33.33333333")]
    [InlineData("1 / 8 =", "0.125")]
    [InlineData("13.5 EE 7 x", "1.35 08")]
    [InlineData("13.5 EE 7 x 9 = INV EE", "1215000000.")]
    [InlineData("1 / 3 x 3 =", "1.")]                                             // 18
    [InlineData("45 sin", ".7071067812")]                                         // 19
    [InlineData("2 / 3 = *fix 2", "0.67")]
    [InlineData("2 / 3 = *fix 0", "1.")]
    [InlineData("2 EE 9 / 3 =", "6.666666667 08")]                                // 20
    [InlineData("2 EE 9 / 3 = *fix 4", "6.6667 08")]
    [InlineData("2 EE 9 / 3 = *fix 4 INV *fix", "6.666666667 08")]
    [InlineData("1 / 2 EE 3 = *fix 2", "5.00-04")]
    [InlineData("1 / 2 EE 3 = *fix 2 INV EE", "0.00")]
    [InlineData("1 / 2 EE 3 = INV EE *fix 5", "0.00050")]
    [InlineData("1234567 + 3 EE 6 =", "4.234567 06")]                             // 21
    [InlineData("5 x 9 x^2 4 =", "20.")]                                          // 22
    [InlineData("30 sin 6 + 35 lnx 21 =", "27.")]
    [InlineData("9 + *sqrt =", "12.")]
    [InlineData("1.6 EE 19 +/- x 6.025 EE 23 =", "9.64 04")]                      // 24
    [InlineData("2.86 y^x .42 +/- =", ".6431707214")]                             // 25
    [InlineData("1460 *xrooty 3.12 =", "10.33274375")]
    [InlineData("1.84 + .39 = / 365 =", "0.006109589")]
    [InlineData("4 / 5 x^2 x", "0.16")]                                           // 27
    [InlineData("4 / 5 x^2 x 7 + 3 x 30 sin y^x 60 cos =", "3.241320344")]
    [InlineData("( 5 + ( 8 / ( 9 - ( 2 / ( 3 + 1 ) ) ) ) )", "5.941176471")]      // 29
    [InlineData("( 5 + ( 8 / ( 9 - ( 2 / ( 3 + 1 =", "5.941176471")]              // 32
    [InlineData("( ( 11.8 - 2.49 ) / 11 ) y^x ( 19 / 16 ) =", ".8203023062")]     // 30
    [InlineData("( 3 x ( 4 y^x ( 2 y^x ( 7 *xrooty 4 ) +/- ) ) )", "4.700043401")] // 31
    [InlineData("10.7 +/- + ( ( 11.5 - 8 ) / ( 11.5 + 8 =", "-10.52051282")]      // 32
    [InlineData("10 *sqrt", "3.16227766")]                                        // 35
    [InlineData("( 8 / 3 ) lnx", "0.980829253")]
    [InlineData(".044 *1/x", "22.72727273")]                                      // 36
    [InlineData(".044 *1/x *Int", "22.")]
    [InlineData("1.2345 INV *Int", "0.2345")]
    [InlineData("1.2345 2nd INV cos", "0.2345")]  // INV after 2nd: same as INV 2nd Int
    [InlineData("( 6 + 19 ) *sqrt - 2 =", "3.")]
    [InlineData("30 sin", "0.5")]                                                 // 38
    [InlineData("*RAD .5 INV sin", ".5235987756")]
    [InlineData("5 x<>t 30 *f(n) 2", "2.5")]                                      // 42
    [InlineData("5 x<>t 30 *f(n) 2 RCL 9", "4.330127019")]
    [InlineData("*RAD *CP 3 x<>t 4 *f(n) 3", "0.927295218")]
    [InlineData("*RAD *CP 3 x<>t 4 *f(n) 3 x<>t", "5.")]
    [InlineData("*pi x^2 / 3 = STO 8", "3.289868134")]                            // 46
    [InlineData("10.4 x 19.2818 STO 1 y^x 5 - 30 x RCL 1 y^x 3 + 9 x RCL 1 + 2 =", "27503708.1")] // 47
    [InlineData("18 STO 1 42 x 3 - *EXC 1 =", "108.")]                            // 49
    [InlineData("18 STO 1 42 x 3 - *EXC 1 = RCL 1", "126.")]
    [InlineData("8 x *pi x^2 / 3 = STO 8 1.08 e^x + 4 = INV *PROD 8 RCL 8", "3.789799785")] // 51
    [InlineData("3.2 y^x 3 + ( STO 1 + 2 y^x 3 ) *sqrt =", "39.15298238")]        // 52
    [InlineData("9 + CE =", "18.")]                                               // 53
    [InlineData("1.401103287 y^x CE =", "1.604057054")]
    [InlineData("( ( 28.7 - 21 ) / ( 42 - 9.8 ) ) x CE *log =", "-.1485873176")]
    // Error conditions, Appendix B
    [InlineData("1 / 0 =", "9.999999999 99", true)]
    [InlineData("0 *1/x", "9.999999999 99", true)]
    [InlineData("1 EE 99 x 10 =", "9.999999999 99", true)]
    [InlineData("1 EE 99 +/- / 10 =", "1.-99", true)]
    [InlineData("9 +/- *sqrt", "3.", true)]
    [InlineData("2 INV sin", "2.", true)]
    [InlineData("2 +/- y^x 3 =", "8.", true)]
    [InlineData("0 y^x 0 =", "1.", false)]
    [InlineData("0 *xrooty 0 =", "1.", true)]
    [InlineData("8.1 / =", "8.1", true)]
    [InlineData("9 + =", "9.", true)]
    [InlineData("9 + = CE", "9.", false)]
    [InlineData("STO =", "0", true)]
    [InlineData("1 EE 51 STO 5 *PROD 5 CE CLR 9 *sqrt", "3.", false)]             // 97
    [InlineData("1 EE 51 STO 5 *PROD 5 CE CLR 9 *sqrt RCL 5", "9.999999999 99", true)]
    // Exact angles
    [InlineData("90 cos", "0.")]
    [InlineData("180 sin", "0.")]
    [InlineData("60 cos", "0.5")]
    [InlineData("45 tan", "1.")]
    [InlineData("1 INV tan", "45.")]
    [InlineData("150 sin", "0.5")]
    [InlineData("30 +/- sin", "-0.5")]
    [InlineData("99.9999999 + .00000009999 = *fix 8", "100.0000000")]
    public void Manual_examples(string keys, string display, bool error = false) => Check(keys, display, error);

    [Fact]
    public void Statistics_example_page_44()
    {
        Keys("*CMs");
        foreach (var (key, n) in new[] { ("96 *f(n) 4", "1."), ("81 *f(n) 4", "2."), ("97 *f(n) 4", "3."), ("97 *f(n) 5", "2."),
                                         ("87 *f(n) 4", "3."), ("70 *f(n) 4", "4."), ("93 *f(n) 4", "5."), ("77 *f(n) 4", "6.") })
            Check(key, n);
        Check("*f(n) 1", "84.");
        Check("*f(n) 0", "9.879271228");
        Check("x^2", "97.6");
        Check("RCL 5", "504.");
    }

    [Fact]
    public void Polynomial_program_page_6()
    {
        Keys("*CP LRN");
        Assert.Equal("00 00", _c.Display.ToString());
        Keys("STO 1 x^2 x 2 + 3 x RCL 1 + 1 = R/S RST LRN");
        // The manual states the function as 2x^2+3x+1.
        Check("2 +/- RST R/S", "3.");
        Check("2 R/S", "15.");
        Check("5 R/S", "66.");
    }

    [Fact]
    public void Cylinder_program_page_60_and_learn_mode_display()
    {
        Keys("*CP LRN x^2");
        Assert.Equal("01 00", _c.Display.ToString());
        Keys("x *pi x R/S = R/S RST");
        Assert.Equal("08 00", _c.Display.ToString());
        Keys("*bst");
        Assert.Equal("07 42", _c.Display.ToString());
        Keys("SST LRN");
        Check("RST 3 R/S", "28.27433388");
        Check("9 R/S", "254.4690049");
    }

    [Fact]
    public void Subroutine_program_page_68()
    {
        Keys("RST LRN RCL 1 *subr 49 RCL 2 *subr 49 RCL 3 R/S RST LRN GTO 49 LRN");
        Assert.Equal("49 00", _c.Display.ToString());
        Keys("( STO 5 x^2 - 3 x RCL 5 - 2 ) SUM 3 *rtn LRN");
        Check("*CMs 7 STO 1 4 STO 2 RST R/S", "28."); // (49-21-2) + (16-12-2)
    }

    [Theory]
    [InlineData("0", "1.")]
    [InlineData("5", "120.")]
    [InlineData("13", "6227020800.")]
    [InlineData("69", "1.711224524 98")]
    public void Factorial_sample(string n, string answer)
    {
        Load("factorial");
        Check($"RST {n} R/S", answer);
        Check($"{n} R/S", answer);
    }

    [Fact]
    public void Quadratic_sample()
    {
        Load("quadratic");
        Keys("RST 1 R/S"); Run();
        Keys("1 +/- R/S"); Run();
        Check("6 +/- R/S", "3.");
        Check("R/S", "-2.");
        Keys("R/S"); Run(); // RST, then stores a again
        Keys("CLR RST 1 R/S"); Run();
        Keys("1 R/S"); Run();
        Check("1 R/S", "1.732050808", error: true);
    }

    [Fact]
    public void Fibonacci_sample_pauses_on_each_number()
    {
        Load("fibonacci");
        var shown = new List<string>();
        _c.Paused += () => shown.Add(_c.Display.ToString());
        Keys("RST R/S");
        while (shown.Count < 8) _c.Step();
        Assert.Equal(["1.", "1.", "2.", "3.", "5.", "8.", "13.", "21."], shown);
        _c.Press(Op.Rs);
        Assert.False(_c.Running);
    }

    [Theory]
    [InlineData("geometry-triangle", "3 4 5", "6.")]
    [InlineData("geometry-triangle", "13 14 15", "84.")]
    [InlineData("geometry-sphere", "2", "33.51032164", "50.26548246")]
    [InlineData("finance-loan-payment", "200000 6 30", "1199.10", "231676.38")]
    [InlineData("finance-compound-interest", "1000 5 10", "1628.89", "628.89")]
    public void Geometry_and_finance_samples(string sample, string inputs, params string[] answers)
    {
        Load(sample);
        for (int round = 0; round < 2; round++) // the second round checks that the program can be reused
        {
            Keys("RST");
            foreach (var input in inputs.Split(' ')) { Keys($"{input} R/S"); Run(); }
            Assert.Equal(answers[0], _c.Display.ToString());
            foreach (var next in answers[1..]) Check("R/S", next);
        }
    }

    [Fact]
    public void Impossible_triangle_flashes()
    {
        Load("geometry-triangle");
        Keys("RST 1 R/S"); Run();
        Keys("1 R/S"); Run();
        Keys("5 R/S"); Run();
        Assert.True(_c.Error);
    }

    [Fact]
    public void Stepping_through_a_program_gives_the_same_answer()
    {
        Load("geometry-sphere");
        Keys("RST 2");
        do Keys("SST"); while (_c.Program[_c.Pc - 1] != Op.Rs);
        Assert.Equal("33.51032164", _c.Display.ToString());
    }

    [Fact]
    public void Countdown_sample() { Load("countdown"); Check("RST 3 R/S", "0."); }

    [Fact]
    public void Comparisons_and_inverse_tests()
    {
        // Returns 1 when x >= 5, else 0; and with INV the reverse.
        Keys("LRN *x>=t 06 0 R/S NOP".Replace("NOP", "*NOP") + " 1 R/S LRN 5 x<>t");
        Check("RST 5 R/S", "1.");
        Check("RST 4.9 R/S", "0.");
        Keys("RST LRN INV *x=t 07 0 R/S *NOP 1 R/S LRN 5 x<>t");
        Check("RST 5 R/S", "0.");
        Check("RST 6 R/S", "1.");
    }

    [Fact]
    public void Only_four_subroutine_levels()
    {
        Keys("LRN *subr 00 LRN RST R/S");
        Run();
        Assert.True(_c.Error);
        Assert.Equal(4, _c.SubroutineLevel);
    }

    [Fact]
    public void Running_past_location_99_flashes()
    {
        Keys("GTO 97 LRN x^2 x^2 *NOP");
        Assert.False(_c.Learn); // leaves learn mode after location 99
        Check("GTO 97 2 R/S", "16.", error: true);
    }

    [Fact]
    public void Limits_on_parentheses_and_pending_operations()
    {
        Keys("( ( ( ( ( ( ( ( (");
        Assert.False(_c.Error);
        Keys("(");
        Assert.True(_c.Error);
        Keys("CLR 1 + ( 1 + ( 1 + ( 1 + ( 1 + ( 1 + ( 1 +");
        Assert.False(_c.Error);
        Keys("( 1 +");
        Assert.True(_c.Error);
    }

    [Fact]
    public void Single_step_needs_two_presses_for_recall()
    {
        Keys("7 STO 9 CLR LRN RCL 9 LRN RST SST");
        Assert.Equal("0", _c.Display.ToString());
        Keys("SST");
        Assert.Equal("7.", _c.Display.ToString());
    }

    [Fact]
    public void Cp_in_a_program_clears_only_t()
    {
        Keys("*CP LRN *CP R/S LRN RST 5 x<>t R/S");
        Run();
        Assert.True(_c.T.IsZero);
        Assert.Equal(Op.Cp, _c.Program[0]);
    }

    [Fact]
    public void Printer()
    {
        var tape = new List<string>();
        _c.Print += tape.Add;
        Keys("LRN *prt *pap R/S LRN 2 *1/x RST R/S");
        Run();
        Assert.Equal(["0.5", ""], tape);
        tape.Clear();
        Keys("GTO 98 *list");
        Assert.Equal(["98  00", "99  00"], tape);
    }

    void Load(string sample) =>
        _c.LoadProgram(ProgramFile.Read(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "samples", sample + ".txt"))).Steps);
}

public class ProgramFileTests
{
    [Fact]
    public void Every_code_survives_a_round_trip()
    {
        var steps = new int[100];
        int i = 1; // leaves a zero in front, which must be kept
        foreach (var code in Op.Names.Keys) steps[i++] = code;
        var text = ProgramFile.Write(steps, "My notes\n\nsecond paragraph");
        var (read, notes) = ProgramFile.Read(text);
        Assert.Equal(steps, read);
        Assert.Equal("My notes\n\nsecond paragraph", notes);
        Assert.Equal(text, ProgramFile.Write(read, notes));
    }

    [Theory]
    [InlineData("00 33 STO\r\n01 05")]
    [InlineData("00 STO\n01 5")]
    [InlineData("\uFEFF# hello\n01  05  5 # last\n00\t33")]
    public void Accepts_variations(string text)
    {
        var steps = ProgramFile.Read(text).Steps;
        Assert.Equal([33, 5, 0], steps[..3]);
    }

    [Theory]
    [InlineData("", "no program steps")]
    [InlineData("00 33 RCL", "Line 1: code 33 is STO")]
    [InlineData("00 33\n00 34", "Line 2: location 00 is given twice")]
    [InlineData("100 33", "not a program location")]
    [InlineData("00 16", "16 is not an SR-56 key code")]
    [InlineData("00 FOO", "\"FOO\" is not an SR-56 key")]
    [InlineData("00", "expected a location")]
    public void Explains_errors(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => ProgramFile.Read(text)).Message);
}
