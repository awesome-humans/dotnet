---
targets: [net11.0, csharp-15]
last-reviewed: 2026-12-18
sources:
  [
    aaron-stannard,
    andrew-lock,
    dotnet-blog,
    jon-skeet,
    mark-seemann,
    meziantou,
    ms-learn,
  ]
---

# Library compatibility

Treat a published library's public API as a contract that the build checks:

- From the second release on, validate each package against the version you last shipped, with `PackageValidationBaselineVersion`. Without a baseline, package validation only checks that the package's target frameworks and runtime-specific assemblies are compatible with each other, so a break against your last release ships unnoticed.
- In a C# library, record the public API in `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt`, so a reviewer sees every change to it.
- Extend, don't modify: add overloads and types beside the ones consumers compiled against.
- Version the package with SemVer and the assembly by major version only, and retire an API with `[Obsolete]` across major versions.

These rules apply to a project that ships as a package, which sets `IsPackable` to `true`, as [templates/Directory.Build.props](../templates/Directory.Build.props) describes. An application that recompiles everything it references on each build can't hit a binary break, only a source or behavioural one.

## Three kinds of break

| Kind        | What fails                                                   | Who finds it                               | What catches it              |
| ----------- | ------------------------------------------------------------ | ------------------------------------------ | ---------------------------- |
| Binary      | Code compiled against the old version can't call the new one | The application, at run time               | Baseline validation          |
| Source      | Existing code stops compiling after an upgrade               | The consumer, at build time                | Partly: the public API files |
| Behavioural | Code compiles and runs, but does something different         | The consumer's users, if the tests miss it | Nothing: design discipline   |

([Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes))

A binary break can crash an application even when its own code hasn't changed. An application that references two libraries, each built against a different version of a third, loads only one copy of it. If one library calls a member the loaded copy removed, "the runtime will throw a MissingMethodException". ([Skeet: Versioning limitations in .NET](https://codeblog.jonskeet.uk/2019/06/30/versioning-limitations-in-net/))

Even a bug fix can be a behavioural break, "if users relied on the previously broken behavior". ([Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes))

## Validate each package against the last release

**From a package's second release on, set `PackageValidationBaselineVersion` to the version you last shipped, and move it forward after each release.** A first release has nothing to compare with, so leave the property out until your first version is on nuget.org. [templates/Directory.Build.targets](../templates/Directory.Build.targets) sets `EnablePackageValidation` for every project with `IsPackable` set to `true`, and sets no baseline, so a first pack passes. The baseline differs per package, so set it in the project file:

```xml
<PropertyGroup>
  <IsPackable>true</IsPackable>
  <!-- The last version published to nuget.org. Move it forward after each release. -->
  <PackageValidationBaselineVersion>1.0.0</PackageValidationBaselineVersion>
</PropertyGroup>
```

Without a baseline, package validation checks a package only against itself. Every runtime-specific implementation must expose the same public API, and every framework-specific build must keep the APIs of the more general builds it can replace, such as `netstandard2.0`. Only the baseline compares it with what consumers already have. ([Microsoft Learn: Package validation](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/overview), [Microsoft Learn: Baseline package validator](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/baseline-version-validator))

On SDK 11.0.100, a package `Compat.Demo` changed `Greet(string name)` in 1.0.0 to `Greet(string name, string greeting = "Hello")` in 1.1.0:

| Check                                                                | Result                                                                                               |
| -------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------- |
| Consumer recompiled against 1.1.0                                    | Builds and runs                                                                                      |
| Consumer built against 1.0.0, run on 1.1.0                           | `MissingMethodException: Method not found: 'System.String Compat.Demo.Greeter.Greet(System.String)'` |
| `dotnet pack` with `EnablePackageValidation` only                    | Packs without an error, so 1.1.0 ships                                                               |
| `dotnet pack` with `PackageValidationBaselineVersion` set to `1.0.0` | Fails with `CP0002: Member 'string Compat.Demo.Greeter.Greet(string)' exists on [Baseline] ...`      |
| `Greet(string)` kept, and `Greet(string, string)` added beside it    | Baseline validation passes, and the consumer built against 1.0.0 runs                                |

An added optional parameter looks safe but is a binary break: most recompiled callers build, but code compiled against the old signature throws a `MissingMethodException`. Microsoft uses it as the example for baseline validation. ([Microsoft Learn: Baseline package validator](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/baseline-version-validator), [Meziantou: Detecting breaking changes between two versions of a NuGet package at packaging time](https://www.meziantou.net/detecting-breaking-changes-between-two-versions-of-a-nuget-package-at-packaging.htm))

**For an intentional break, generate a suppression file and commit it.** Pack once with `-p:GenerateCompatibilitySuppressionFile=true`. The SDK writes `CompatibilitySuppressions.xml` beside the project, with one entry per [CP0002](https://learn.microsoft.com/dotnet/fundamentals/apicompat/diagnostic-ids) or other diagnostic, and reads it on each later pack. The file "should be checked into source control to document and review the breaking changes made in a PR". Delete it when you move the baseline past the break. ([Microsoft Learn: Baseline package validator](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/baseline-version-validator))

Package validation has been in the SDK since .NET 6, and it's still opt-in. ([.NET Blog: Package Validation](https://devblogs.microsoft.com/dotnet/package-validation/))

## Record the public API in the repository

**Add `Microsoft.CodeAnalysis.PublicApiAnalyzers` to every packable C# project, with `#nullable enable` as the first line of both of its files.** [templates/Directory.Build.targets](../templates/Directory.Build.targets) adds the package for every C# project with `IsPackable` set to `true`, and [templates/Directory.Packages.props](../templates/Directory.Packages.props) pins it. Create empty `PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` files beside the project file. The analyzer reads them without an `AdditionalFiles` entry.

- [RS0016](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/Microsoft.CodeAnalysis.PublicApiAnalyzers.md) reports a public symbol that the files don't list, and [RS0017](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/Microsoft.CodeAnalysis.PublicApiAnalyzers.md) reports a listed symbol that no longer exists. With `TreatWarningsAsErrors`, both fail the build, so each new public member needs one line in the pull request.
- With `#nullable enable` at the top of the files, they record each reference type's annotation, and a changed annotation fails the build with RS0016 and RS0017. Without it, [RS0037](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/Microsoft.CodeAnalysis.PublicApiAnalyzers.md) fails the build.
- New entries go in `PublicAPI.Unshipped.txt`. When you release, move them to `PublicAPI.Shipped.txt`. An entry still in the unshipped file hasn't reached a consumer, so you can change it without a break.
- **When the public API differs between target frameworks, put each difference in a per-target pair.** One pair can't describe both: a `net11.0`-only member listed there fails the `net8.0` build with RS0017, and left out, it fails the `net11.0` build with RS0016. Keep the shared API in the root files. Add `PublicAPI/<target>/PublicAPI.Shipped.txt` and `PublicAPI.Unshipped.txt` for each target, and list them with `<AdditionalFiles Include="PublicAPI/$(TargetFramework)/PublicAPI.Shipped.txt" />` and the same for the unshipped file. On SDK 11.0.100, a `net11.0` and `net8.0` library builds that way.

([Roslyn: PublicApiAnalyzers](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/Microsoft.CodeAnalysis.PublicApiAnalyzers.md), [Roslyn: PublicApiAnalyzers help](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/PublicApiAnalyzers/PublicApiAnalyzers.Help.md#conditional-api-differences))

Roslyn analyzers don't run in an F# build, so the template doesn't add the package to an F# project. Record an F# library's API with a snapshot test instead, in a C# test project that references the library. The test generates the API from the compiled assembly with `PublicApi.Generate` from Meziantou.Framework.PublicApiGenerator. It then compares each generated file with a snapshot through Meziantou.Framework.SnapshotTesting, which [testing.md](testing.md) already uses. The test project is C# because the snapshot library's source-path handling works only there, as [testing.md](testing.md) describes. Lock's PublicApiGenerator test works the same way, but it needs Verify, a second snapshot library. ([Lock: Preventing breaking changes in public APIs with PublicApiGenerator](https://andrewlock.net/preventing-breaking-changes-in-public-apis-with-publicapigenerator/), [Meziantou: Generate and review the public API of a .NET library](https://www.meziantou.net/generate-and-review-the-public-api-of-a-dotnet-library.htm))

Baseline validation fails the pack, but a reviewer doesn't see the change while the pull request is open, and it ignores additions. The public API files show both. They don't replace the baseline, because only the baseline checks against what shipped. Lock: "Neither of these approaches will prevent breaking changes to your API, but they both provide a way for you to document and track what your public API is."

Microsoft uses the analyzer on its own libraries. Lock finds it "tedious that the analyzer breaks the build _every_ time I add a public type", and that friction is the reason to choose it here: a new public member is a commitment that deserves a deliberate line in review. A snapshot of the API rendered as C#, with PublicApiGenerator or Meziantou.Framework.PublicApiGenerator, reads more easily, but nothing fails until a test or a separate CI step runs. ([Lock: Preventing breaking changes in public APIs with PublicApiGenerator](https://andrewlock.net/preventing-breaking-changes-in-public-apis-with-publicapigenerator/), [Meziantou: Generate and review the public API of a .NET library](https://www.meziantou.net/generate-and-review-the-public-api-of-a-dotnet-library.htm))

## Extend, don't modify

**Never change a shipped member's signature or behaviour. Add a new member beside it, and make new behaviour opt-in.** Stannard: "Previous functionality, schema, or behavior is immutable and not open for modification. New functionality, schema, or behavior can be introduced through new constructs only and ideally those should be opt-in." ([Stannard: Professional Open Source: Extend-Only Design](https://aaronstannard.com/extend-only-design/), [Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes))

Check each change to a public type against Microsoft's rules table. Library authors "can also use these criteria to evaluate changes to their libraries". The rules most likely to surprise you:

- **Don't rename a parameter, even to change its case.** Callers use named arguments, and `dynamic` binds late.
- **Don't add or remove `virtual` on a member.** Callers compiled earlier might call it non-virtually.
- **Don't seal a type that was unsealed.**
- **Don't add a default instance member to an interface that a `ref struct` might implement.** From C# 13, a `ref struct` can implement an interface, but it must implement every instance member itself, so the new member breaks its build. Where you expect a contract to grow, use an abstract base class.
- **Don't add an instance field to a struct with no non-public fields.** Callers can declare it without calling a constructor, and code compiled with `[SkipLocalsInit]` then reads uninitialised memory.
- **Don't change a parameter's default value.** Existing binaries keep the old value compiled in, and recompiled callers silently get the new one. Removing a default is a source break.
- **Don't add an overload that "precludes an existing overload and defines a different behavior".** Existing binaries keep calling the old one, and recompiled callers switch.

([Microsoft Learn: .NET API changes that affect compatibility](https://learn.microsoft.com/dotnet/core/compatibility/library-change-rules), [Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes))

The rule covers wire and persistence formats too, and Stannard calls wire compatibility "the most important type of compatibility if you need it". ([Stannard: Maintaining API, Binary, and Wire Compatibility](https://aaronstannard.com/oss-compatibility-standards/))

## C# 14 and 15 changes to an existing API

Checked on SDK 11.0.100:

- **A new `ReadOnlySpan<T>` overload changes what array callers bind to.** With `Sum(IEnumerable<int>)` shipped, adding `Sum(ReadOnlySpan<int>)` makes a C# 13 call with an `int[]` fail with [CS0121](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/overload-resolution), an ambiguous call. A C# 14 or 15 caller binds to the span overload when it recompiles. Baseline validation sees neither, because the new overload is an addition.
- **Give the new span overload `[OverloadResolutionPriority(1)]` when no shipped overload takes a type that converts to the new span type, such as when the only one takes `IEnumerable<T>`.** Callers on C# 13, 14, and 15 then all bind to it without an error. Microsoft calls this the attribute's "primary use case", and says to use it "as a last resort". Adding it to an existing overload, or changing its value, can itself be a breaking change, so put it only on the new overload.
- **Add the span overload in a major version.** It changes behaviour for a null array: a null `int[]` that reached `Sum(IEnumerable<int>)` and threw `ArgumentNullException` converts to an empty span, so `Sum` returns 0. The overload alone causes this on C# 14 and 15, and the attribute adds C# 13 callers. The span overload can't tell a null array from an empty one, so it's the overload that "defines a different behavior" in Microsoft's rules, and baseline validation doesn't see it.
- **Leave the attribute off when any shipped overload takes a type that converts to the new span type, such as `T[]`, `Span<T>`, or `string` beside `ReadOnlySpan<char>`, even beside one that takes `IEnumerable<T>`.** The new overload makes no call with that type ambiguous, so the attribute only moves callers. Beside `T[]`, array callers stay on `T[]` on every version, and the attribute moves them to the span overload on C# 13, 14, and 15. Beside `Span<T>`, array callers stay only on C# 13, because C# 14 and 15 move them to the new span overload anyway. The attribute moves C# 13 array callers too, and every `Span<T>` caller. With `IEnumerable<T>` shipped beside `Span<T>`, a C# 13 array call is already ambiguous before the new overload, and the attribute still moves every `Span<T>` caller. Beside `string`, string callers stay on `string` on every version, and the attribute moves them all, so a null string becomes an empty span instead of throwing. Baseline validation doesn't see any of these moves.
- **The attribute doesn't help a caller on C# 12 or earlier.** The compiler honours it from C# 13. A caller on an older language version, such as a `net8.0` project at its default, C# 12, ignores it and still gets CS0121, so for that caller the new overload stays a source break.
- **For a target older than .NET 9, declare the attribute `internal` yourself.** `OverloadResolutionPriorityAttribute` ships in .NET 9, so a `net8.0` or `netstandard2.0` build of the library fails with [CS0246](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/assembly-references). The compiler recognises the attribute by its full name, so an internal copy in `System.Runtime.CompilerServices` works, as the second sample shows. On SDK 11.0.100, a `net8.0` caller on C# 13 binds to the span overload of the `net8.0` build. Keep the copy internal: Meziantou warns that a polyfill in the public API "may cause issues when using the library from a project with newer TFMs". If the library already references Meziantou.Polyfill, it generates the same attribute.
- **Don't change the collection type of a `params` parameter,** such as from `params T[]` to `params ReadOnlySpan<T>`. It changes the method's signature, so it's a binary break.
- **Converting classic extension methods to extension blocks is safe.** "Both forms generate identical IL, so callers can't distinguish between them." The extension-members opinion in [csharp.md](csharp.md) costs a library nothing.
- **The `field` keyword is safe for callers.** Its backing field is named `<Name>k__BackingField`, like an auto-property's. Replacing a hand-written field, such as `_name`, breaks code that reflects over that private field by name, such as a field-based serializer.

```csharp
using System.Runtime.CompilerServices;

namespace Acme.Statistics;

public static class Stats
{
    // Shipped in 1.0.
    public static int Sum(IEnumerable<int> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.Sum();
    }

    // Added in 2.0. Without the attribute, a C# 13 caller that passes an int[] gets CS0121.
    // A C# 12 caller gets CS0121 with or without the attribute, because C# 12 ignores it.
    // A C# 13 caller with the attribute, or a C# 14 or 15 caller, binds a null int[] here as an
    // empty span, so Sum returns 0 where 1.0 threw.
    [OverloadResolutionPriority(1)]
    public static int Sum(ReadOnlySpan<int> values)
    {
        var total = 0;
        foreach (var value in values)
        {
            total = checked(total + value);
        }

        return total;
    }
}
```

For a `netstandard2.0` target, also reference the [System.Memory](https://www.nuget.org/packages/System.Memory) package, which supplies `ReadOnlySpan<T>` there. Without it, the span overload fails to build with CS0246. On SDK 11.0.100, both samples build for `netstandard2.0` with it, and for `net8.0` and `net11.0` without it.

```csharp
// For a net8.0 or netstandard2.0 target. .NET 9 and later define the attribute.
#if !NET9_0_OR_GREATER
namespace System.Runtime.CompilerServices;

[AttributeUsage(
    AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property,
    Inherited = false)]
internal sealed class OverloadResolutionPriorityAttribute(int priority) : Attribute
{
    public int Priority { get; } = priority;
}
#endif
```

([Microsoft Learn: .NET API changes that affect compatibility](https://learn.microsoft.com/dotnet/core/compatibility/library-change-rules), [Microsoft Learn: OverloadResolutionPriorityAttribute Class](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.overloadresolutionpriorityattribute), [Meziantou: Polyfills in .NET to ease multi-targeting](https://www.meziantou.net/polyfills-in-dotnet-to-ease-multi-targeting.htm), [Meziantou.Polyfill](https://github.com/meziantou/Meziantou.Polyfill), [Microsoft Learn: OverloadResolutionPriority attribute](https://learn.microsoft.com/dotnet/csharp/language-reference/attributes/general#overloadresolutionpriority-attribute), [Microsoft Learn: What's new in C# 13](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-13), [Microsoft Learn: C# language versioning](https://learn.microsoft.com/dotnet/csharp/language-reference/language-versioning))

## Versioning

**Version the package with SemVer 2.0.0, and set `AssemblyVersion` to the major version only.**

| Version                             | Rule                                                                                                          |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| Package version                     | SemVer 2.0.0, with a prerelease suffix on any unstable release                                                |
| `AssemblyVersion`                   | `<major>.0.0.0`, in step with the package's major version. Never leave it fixed                               |
| `AssemblyInformationalVersion`      | Don't set it. Source Link sets it to the package version plus the commit                                      |
| Assembly name and strong-naming key | In an update to the same package ID, never change the assembly name, and never add, remove, or change the key |

([Microsoft Learn: Versioning and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/versioning), [Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes))

**Release every break that baseline validation reports in a new major version, unless the API is marked `[Experimental]`.** Seemann: "I find Semantic Versioning useful as it is." ([Seemann: Phased breaking changes](https://blog.ploeh.dk/2025/03/17/phased-breaking-changes/)) The tools make that strictness cheap: a binary break fails the pack, and its suppression file puts the decision in review.

**Mark an API that isn't stable yet with `[Experimental]` and your own diagnostic ID, and change it in a minor version.** Stannard ships some breaks without a major version, where "it's part of an experimental or deprecated public API", and calls strict SemVer "hilariously impractical". `[Experimental]` makes that exception visible: each consumer opts in to the diagnostic ID, and so accepts a break there in advance. Microsoft: "If you want to ship a stable package that contains some preview quality APIs, you should mark those APIs using `[Experimental]`. Make sure to use your own diagnostic ID". ([Stannard: Practical vs. Strict Semantic Versioning](https://aaronstannard.com/oss-semver/), [Microsoft Learn: Preview APIs](https://learn.microsoft.com/dotnet/fundamentals/runtime-libraries/preview-apis))

Baseline validation doesn't read the attribute. On SDK 11.0.100, adding a parameter to an `[Experimental]` method fails the pack with CP0002, like any other member. Pack once with `-p:GenerateCompatibilitySuppressionFile=true`, check that every new entry in `CompatibilitySuppressions.xml` targets an experimental member, and commit the file, so the review shows which experimental APIs changed. ([Microsoft Learn: Baseline package validator](https://learn.microsoft.com/dotnet/fundamentals/apicompat/package-validation/baseline-version-validator))

**To rewrite a library, publish it under a new package ID, with a new assembly name and a new root namespace.** Microsoft says to "consider publishing a major rewrite of a library as a new NuGet package". The new ID alone doesn't let both versions load. Checked on SDK 11.0.100, with an app that references `Acme.Text` 1.0.0 and its rewrite:

| Rewrite keeps                                        | Result                                                                                                                                             |
| ---------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- |
| The assembly name `Acme.Text`                        | Builds without a warning, but only the rewrite's `Acme.Text.dll` reaches `bin`, so a call compiled against 1.0.0 runs the rewrite                  |
| The namespace `Acme.Text`, under a new assembly name | Fails with [CS0433](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/cs0433), because `Acme.Text.Greeter` is in both |
| Neither, as `Acme.Text.Ns`                           | Builds, and calls both versions                                                                                                                    |

([Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes), [Skeet: Options for .NET's versioning issues](https://codeblog.jonskeet.uk/2019/10/25/options-for-nets-versioning-issues/))

## Deprecation

**Retire an API over three major versions: mark it `[Obsolete]` in one, make it an error in the next, and delete it in the one after.** Seemann: "Only in version 5.0.0 can you entirely delete it", and "this whole process may take years. I find that appropriate." ([Seemann: Phased breaking changes](https://blog.ploeh.dk/2025/03/17/phased-breaking-changes/))

Give each retirement its own `DiagnosticId`, and a `UrlFormat` that links to the migration notes. A consumer can then suppress one retirement without silencing every [CS0618](https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/cs0618) warning, and each warning links to the replacement. ([Microsoft Learn: ObsoleteAttribute](https://learn.microsoft.com/dotnet/api/system.obsoleteattribute))

```csharp
namespace Acme.Greetings;

public static class Greeter
{
    // 2.0 marks it. 3.0 sets error: true. 4.0 deletes it.
    [Obsolete(
        "Use Greet(string, string) instead.",
        DiagnosticId = "ACME0001",
        UrlFormat = "https://example.com/acme/obsoletions/{0}")]
    public static string Greet(string name) => Greet(name, "Hello");

    public static string Greet(string name, string greeting) => $"{greeting}, {name}";
}
```

In a low- or mid-level library, such as a serializer, a parser, or an ORM, keep an obsolete member indefinitely if it costs little to maintain. Its consumers can't control their transitive dependencies, so a removal reaches them as a binary break. Stannard measures the wait before a removal "in years". ([Microsoft Learn: Breaking changes and .NET libraries](https://learn.microsoft.com/dotnet/standard/library-guidance/breaking-changes), [Stannard: Professional Open Source: Extend-Only Design](https://aaronstannard.com/extend-only-design/))
