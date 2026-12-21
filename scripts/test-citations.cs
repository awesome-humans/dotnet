#!/usr/bin/env dotnet
#:include Citations.cs
#:property Nullable=enable
#:property TreatWarningsAsErrors=true

// Tests Citations.cs, which build-site.cs uses to stage the citation-free copy of each opinion.
// Each case is an input and the copy it should give: what goes, what stays, and how the line
// and the blank lines around it read afterwards.
//
// A .NET 11 file-based app: no project, no build step. Run it from the repository root,
// through its recipe as CI does, or directly:
//
//     just test-citations
//     dotnet run scripts/test-citations.cs
//     ./scripts/test-citations.cs      (the shebang above)
//
// Exit codes: 0 every case passed, 1 a case failed.

(string Name, string Input, string Expected)[] cases =
[
    (
        "a citation goes with the space before it",
        "Use C# 14 ([Lock: Title](../AWESOME-HUMANS.md#lock)).",
        "Use C# 14."
    ),
    (
        "every link in a group goes, and a note with them",
        "It's fine ([A: B](https://a.example/), [C](https://c.example/)), and so is this ([D: E (F)](https://d.example/), reviewed 2018-10-08; sponsored).",
        "It's fine, and so is this."
    ),
    (
        "a quote that ends its sentence keeps one full stop",
        "It says \"use a thread.\" ([A: B](https://a.example/)). Next.",
        "It says \"use a thread.\" Next."
    ),
    (
        "a link in the prose stays",
        "Read [project-structure.md](project-structure.md#layout), as [Lock: Title](https://a.example/) shows (see [this](https://b.example/)).",
        "Read [project-structure.md](project-structure.md#layout), as [Lock: Title](https://a.example/) shows (see [this](https://b.example/))."
    ),
    (
        "a group that only names diagnostics stays",
        "Auto-implemented properties ([IDE0032](https://a.example/)) and analysers ([`CA1307`](https://b.example/), [MA0053](https://c.example/)).",
        "Auto-implemented properties ([IDE0032](https://a.example/)) and analysers ([`CA1307`](https://b.example/), [MA0053](https://c.example/))."
    ),
    (
        "a line of citations goes without doubling the blank line",
        "| a | b |\n\n([A: B](https://a.example/))\n\nNext.",
        "| a | b |\n\nNext."
    ),
    (
        "code is left alone",
        "Write `F([x](y))` here.\n\n```csharp\nvar a = G([b](c));\n```\n",
        "Write `F([x](y))` here.\n\n```csharp\nvar a = G([b](c));\n```\n"
    ),
    (
        "a group the line never closes stays",
        "Unclosed ([A: B](https://a.example/), and more",
        "Unclosed ([A: B](https://a.example/), and more"
    ),
    (
        "a house block loses its citations too",
        "/// house | simon-mckenna\n\n**House:** Pin the SDK ([A: B](https://a.example/)).\n\n///\n",
        "/// house | simon-mckenna\n\n**House:** Pin the SDK.\n\n///\n"
    ),
];

int failed = 0;
foreach ((string name, string input, string expected) in cases)
{
    string actual = Citations.Strip(input);
    if (actual != expected)
    {
        failed++;
        Console.Error.WriteLine($"{name}:\n  expected: {expected}\n  actual:   {actual}");
    }
}

if (failed > 0)
{
    Console.Error.WriteLine($"{failed} of {cases.Length} cases failed.");
    return 1;
}

Console.WriteLine($"All {cases.Length} Citations.cs cases pass.");
return 0;
