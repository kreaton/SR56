using System.Text;

namespace Sr56.Core;

/// <summary>
/// The text format for programs. Leading "#" lines are notes; each step is "location code key",
/// for example "00  33  STO". Either the code or the key name may be left out.
/// </summary>
public static class ProgramFile
{
    const string Header = "SR-56 program";
    const string Columns = "Loc Code Key";

    public static string Write(IReadOnlyList<int> steps, string notes)
    {
        var sb = new StringBuilder($"# {Header}\n");
        foreach (var line in notes.ReplaceLineEndings("\n").TrimEnd().Split('\n'))
            sb.Append(line.Length == 0 ? "#\n" : $"# {line}\n");
        sb.Append($"\n# {Columns}\n");
        int last = steps.Count - 1;
        while (last >= 0 && steps[last] == 0) last--;
        for (int i = 0; i <= last; i++)
            sb.Append($"{i:00}  {steps[i]:00}   {Op.Names[steps[i]]}\n");
        return sb.ToString();
    }

    /// <exception cref="FormatException">The text is not a valid program; the message names the line.</exception>
    public static (int[] Steps, string Notes) Read(string text)
    {
        var steps = new int[Calculator.ProgramSize];
        var seen = new bool[steps.Length];
        var notes = new List<string>();
        var lines = text.TrimStart('\uFEFF').ReplaceLineEndings("\n").Split('\n');
        for (int n = 0; n < lines.Length; n++)
        {
            var line = lines[n].Trim();
            if (line.StartsWith('#'))
            {
                var note = line[1..];
                if (note.StartsWith(' ')) note = note[1..];
                if (!seen.Contains(true) && note != Header && note != Columns) notes.Add(note);
                continue;
            }
            int hash = line.IndexOf('#');
            if (hash >= 0) line = line[..hash];
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            FormatException Bad(string why) => new($"Line {n + 1}: {why}");
            if (parts[0].Length > 2 || !parts[0].All(char.IsAsciiDigit))
                throw Bad($"\"{parts[0]}\" is not a program location from 00 to 99.");
            int loc = int.Parse(parts[0]);
            if (parts.Length is < 2 or > 3) throw Bad("expected a location, a code and a key name.");
            if (seen[loc]) throw Bad($"location {loc:00} is given twice.");

            int code;
            if (parts[1].Length == 2 && parts[1].All(char.IsAsciiDigit)) code = int.Parse(parts[1]);
            else if (!Op.TryParse(parts[1], out code)) throw Bad($"\"{parts[1]}\" is not an SR-56 key.");
            if (!Op.Names.ContainsKey(code)) throw Bad($"{code:00} is not an SR-56 key code.");
            if (parts.Length == 3)
            {
                if (!Op.TryParse(parts[2], out int named)) throw Bad($"\"{parts[2]}\" is not an SR-56 key.");
                if (named != code) throw Bad($"code {code:00} is {Op.Names[code]}, but the line says {parts[2]}.");
            }
            steps[loc] = code;
            seen[loc] = true;
        }
        if (!seen.Contains(true)) throw new FormatException("The file has no program steps.");
        return (steps, string.Join("\n", notes).Trim());
    }
}
