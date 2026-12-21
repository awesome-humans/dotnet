// Shared by the site build, through `#:include Citations.cs`. Not a file-based app itself: it
// declares no top-level statements.
//
// The citation-free copy of an opinion, which build-site.cs stages beside its cited copy for an
// agent that applies the rules rather than checks them, such as follow-opinions and
// review-project (awesome-humans/dotnet#252). Their reports name the opinion, not the source,
// so the citations are context they carry and never use.
//
// A citation is a parenthesised group that opens with a link, at the end of the sentence,
// bullet, or block it covers (awesome-humans/website: Writing style), such as
// ([Lock: Title](https://…), [Title](https://…)) or ([Title](https://…), reviewed 2018-10-08).
// Removing each one, with the space before it, and nothing else leaves the prose as it is. A
// line that held only citations goes, and so does the blank line it leaves doubled. Fenced code
// blocks and code spans are left alone, and so is a group that only names diagnostics, such as
// ([IDE0032](https://…)), because the ID is part of the rule, not its source.

using System.Text;
using System.Text.RegularExpressions;

internal static partial class Citations
{
    /// <summary>The text with every citation removed.</summary>
    internal static string Strip(string text)
    {
        List<string> kept = [];
        string? fence = null;
        // A line that held only citations was dropped, so a blank line next would double the
        // one before it.
        bool dropped = false;
        foreach (string line in text.ReplaceLineEndings("\n").Split('\n'))
        {
            string? marker = FenceMarker(line);
            if (fence is not null)
            {
                if (marker is not null && Closes(fence, marker, line))
                {
                    fence = null;
                }

                kept.Add(line);
                dropped = false;
                continue;
            }

            if (marker is not null)
            {
                fence = marker;
                kept.Add(line);
                dropped = false;
                continue;
            }

            string stripped = StripLine(line);
            if (string.IsNullOrWhiteSpace(stripped) && !string.IsNullOrWhiteSpace(line))
            {
                dropped = kept.Count > 0 && string.IsNullOrWhiteSpace(kept[^1]);
                continue;
            }

            if (dropped && string.IsNullOrWhiteSpace(stripped))
            {
                dropped = false;
                continue;
            }

            dropped = false;
            kept.Add(stripped);
        }

        return string.Join("\n", kept);
    }

    // The backticks or tildes that open or close a fenced code block on this line, if it's one.
    private static string? FenceMarker(string line)
    {
        string trimmed = line.TrimStart();
        if (trimmed.Length == 0 || trimmed[0] is not ('`' or '~'))
        {
            return null;
        }

        int length = trimmed.TakeWhile(next => next == trimmed[0]).Count();
        return length >= 3 ? trimmed[..length] : null;
    }

    // Whether a marker closes the fence that open opened: the same character, at least as many,
    // and nothing after it.
    private static bool Closes(string open, string marker, string line) =>
        marker[0] == open[0]
        && marker.Length >= open.Length
        && string.IsNullOrWhiteSpace(line.TrimStart()[marker.Length..]);

    // One line outside a fenced block, with each citation and the space before it removed.
    private static string StripLine(string line)
    {
        StringBuilder output = new(line.Length);
        int at = 0;
        while (at < line.Length)
        {
            if (line[at] == '`')
            {
                int end = CodeSpanEnd(line, at);
                output.Append(line, at, end - at);
                at = end;
            }
            else if (string.CompareOrdinal(line, at, "([", 0, 2) == 0 && GroupEnd(line, at) is int close && !Diagnostics().IsMatch(line[at..(close + 1)]))
            {
                if (output.Length > 0 && output[^1] == ' ')
                {
                    output.Length--;
                }

                at = close + 1;
                // A citation that opened the line leaves no space to remove before it.
                if (output.Length == 0 && at < line.Length && line[at] == ' ')
                {
                    at++;
                }

                // A quote that ends its own sentence, cited before the full stop, would end in two.
                if (at < line.Length && line[at] == '.' && output.ToString().TrimEnd('"', '\'', '\u201d', '*', '_') is [.., '.' or '!' or '?'])
                {
                    at++;
                }
            }
            else
            {
                output.Append(line[at]);
                at++;
            }
        }

        return output.ToString();
    }

    // A parenthesised group of links whose text is each a diagnostic ID, such as CA1307 or IDE0032.
    [GeneratedRegex(@"\A\((?:\[`?[A-Z]+[0-9]{3,}`?\]\([^)\s]+\)(?:, |\)\z))+\z")]
    private static partial Regex Diagnostics();

    // The end of the code span that opens at start: past the closing run of as many backticks,
    // or the end of the line when it has none, which leaves the rest as written.
    private static int CodeSpanEnd(string line, int start)
    {
        int run = RunLength(line, start);
        int at = start + run;
        while (line.IndexOf('`', at) is int found and not -1)
        {
            int length = RunLength(line, found);
            if (length == run)
            {
                return found + length;
            }

            at = found + length;
        }

        return line.Length;
    }

    private static int RunLength(string line, int start)
    {
        int end = start;
        while (end < line.Length && line[end] == '`')
        {
            end++;
        }

        return end - start;
    }

    // The index of the parenthesis that closes the group opening at start, skipping code spans,
    // or null when the line doesn't close it.
    private static int? GroupEnd(string line, int start)
    {
        int depth = 0;
        int at = start;
        while (at < line.Length)
        {
            switch (line[at])
            {
                case '`':
                    at = CodeSpanEnd(line, at);
                    continue;
                case '(':
                    depth++;
                    break;
                case ')':
                    depth--;
                    if (depth == 0)
                    {
                        return at;
                    }

                    break;
            }

            at++;
        }

        return null;
    }
}
