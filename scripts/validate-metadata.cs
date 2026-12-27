#!/usr/bin/env dotnet
#:package YamlDotNet@18.1.2
#:include Opinions.cs
#:include Frontmatter.cs
#:include CommentHeader.cs
// PublishAot is on by default for file-based apps, and YamlDotNet's reflection-based
// builder trips its analyzer (IL3050). These scripts are run, never published, so turn
// AOT off instead of suppressing an accurate diagnostic.
#:property PublishAot=false
#:property Nullable=enable
#:property TreatWarningsAsErrors=true

// Verifies that every resource has the metadata fields agents/metadata.md requires
// (targets, last-reviewed, and sources), that the dates are ISO 8601, and that each
// sources list is in ordinal order.
//
// Three resource kinds record them two ways. opinions/ and research/ use YAML
// frontmatter; templates/ use a first-line comment header, because an XML or INI file
// can't open with a `---` block and stay valid for the tools that read it. One
// required set spans both syntaxes, so they can't drift apart.
//
// A .NET 11 file-based app: no project, no build step, sharing its helpers with the
// other checks via #:include. Run it from the repository root, through its
// recipe as CI does, or directly:
//
//     just validate-metadata
//     dotnet run scripts/validate-metadata.cs
//     ./scripts/validate-metadata.cs      (the shebang above)
//
// Exit codes: 0 clean, 1 findings printed, 2 not run from the repository root.

using System.Collections;
using System.Globalization;
using YamlDotNet.Serialization;

if (!Opinions.DirectoryExists)
{
    Console.Error.WriteLine($"No {Opinions.DirectoryName}/ directory here: run this script from the repository root.");
    return 2;
}

string[] required = ["targets", "last-reviewed", "sources"];

// A research topic must not have a status: a topic on disk is unresolved by definition,
// and deletion is the only promotion signal (agents/metadata.md). It's rejected rather than
// ignored, so the retired field can't come back.
string[] researchForbidden = ["status"];

string[] listFields = ["targets", "sources"];

string[] dateFields = ["last-reviewed"];

List<string> errors = [];
IDeserializer deserializer = new DeserializerBuilder().Build();

List<(string Path, IDictionary? Fields, string? Error, string[] Forbidden)> resources = [];

string[] opinions = Opinions.Names();
if (opinions.Length == 0)
{
    errors.Add($"no markdown files found under {Opinions.DirectoryName}/");
}

foreach (string name in opinions)
{
    string path = Opinions.PathOf(name);
    resources.Add((path, Frontmatter.Read(deserializer, path, out string? error), error, []));
}

// research/ is staging, and empty once every topic is resolved, because resolve-research
// deletes the file it finishes with. An empty or absent directory isn't a finding.
string[] research = MarkdownIn("research");

foreach (string path in research)
{
    resources.Add((path, Frontmatter.Read(deserializer, path, out string? error), error, researchForbidden));
}

string[] templates = CommentHeader.Files();
if (templates.Length == 0)
{
    errors.Add($"no files with a comment header under {CommentHeader.TemplatesDirectory}/");
}

foreach (string path in templates)
{
    resources.Add((path, CommentHeader.Read(path, out string? error), error, []));
}

foreach ((string path, IDictionary? fields, string? readError, string[] fieldsForbidden) in resources)
{
    if (fields is null)
    {
        errors.Add($"{path}: {readError}");
        continue;
    }

    foreach (string field in required)
    {
        if (!fields.Contains(field) || IsEmpty(fields[field]))
        {
            errors.Add($"{path}: missing or empty metadata field '{field}'");
        }
    }

    foreach (string field in listFields)
    {
        // The required-field check above reports an empty value.
        if (!fields.Contains(field) || IsEmpty(fields[field]))
        {
            continue;
        }

        if (ListItems(fields[field]) is not string[] items)
        {
            errors.Add($"{path}: '{field}' must be a list");
        }
        else if (items.Contains(""))
        {
            errors.Add($"{path}: '{field}' has an empty item");
        }
    }

    foreach (string field in fieldsForbidden)
    {
        if (fields.Contains(field))
        {
            errors.Add($"{path}: field '{field}' isn't allowed here");
        }
    }

    foreach (string field in dateFields)
    {
        // YamlDotNet might hand back an already-parsed date for an unquoted YAML scalar,
        // but a comment header always arrives as text. Only text needs the format check:
        // a value YAML read as a date was written as one.
        if (fields.Contains(field) && fields[field] is string text && !IsIsoDate(text))
        {
            errors.Add($"{path}: '{field}' is '{text}', not an ISO 8601 date (YYYY-MM-DD)");
        }
    }

    // agents/metadata.md: a sources list is sorted by ID, `house` included. One order means two
    // edits that add the same source land on the same line, and a reader scanning for an
    // ID knows where to look.
    if (fields.Contains("sources") && ListItems(fields["sources"]) is string[] ids && !ids.Contains(""))
    {
        string[] sorted = [.. ids.Order(StringComparer.Ordinal)];
        if (!ids.SequenceEqual(sorted, StringComparer.Ordinal))
        {
            errors.Add($"{path}: 'sources' isn't sorted; expected [{string.Join(", ", sorted)}]");
        }
    }
}

if (errors.Count > 0)
{
    Console.WriteLine("Resource metadata validation failed:");
    foreach (string error in errors)
    {
        Console.WriteLine($"  - {error}");
    }

    return 1;
}

Console.WriteLine(
    $"All {resources.Count} resources have valid metadata "
    + $"({opinions.Length} opinions, {research.Length} research, {templates.Length} templates).");
return 0;

// A key that is present but holds nothing (null, "", []) is as much a gap as
// a missing key, so both fail the same way.
static bool IsEmpty(object? value) => value switch
{
    null => true,
    string text => text.Length == 0,
    ICollection collection => collection.Count == 0,
    _ => false,
};

// A field's items in declared order: a YAML list from frontmatter, or the comma-separated
// text of a comment header. Each item is trimmed, and a blank one is kept, so it's reported.
// Null when the value is neither.
static string[]? ListItems(object? value) => value switch
{
    string text => text.Split(',', StringSplitOptions.TrimEntries),
    IList list => [.. list.Cast<object?>().Select(entry => entry?.ToString()?.Trim() ?? "")],
    _ => null,
};

// agents/metadata.md: dates are ISO 8601, always absolute, never relative. An exact parse is
// what rejects "yesterday" and "August 2026" as well as 20-08-2026.
static bool IsIsoDate(string text) =>
    DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

static string[] MarkdownIn(string directory)
{
    if (!Directory.Exists(directory))
    {
        return [];
    }

    return
    [
        .. new DirectoryInfo(directory)
            .EnumerateFiles("*.md")
            .Select(file => $"{directory}/{file.Name}")
            .Order(StringComparer.Ordinal),
    ];
}
