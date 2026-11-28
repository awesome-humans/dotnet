---
targets: [net11.0, csharp-15]
last-reviewed: 2026-11-28
sources: [mark-seemann, meziantou, ms-learn, stephen-toub]
---

# Sealed classes: seal by default, public classes included

Seal every class and record that isn't designed for inheritance, whatever its accessibility. A type designed for inheritance says so in its declaration: it's `abstract` or `closed`, or it has a `virtual` member. The intent of this topic is deciding.

Three roster sources recommend the default, and one disagrees for public framework types:

- **`meziantou`:** "A class should be sealed unless it is explicitly designed for inheritance – you can always remove the modifier later if needed."
- **`mark-seemann`:** "I've begun to routinely seal new classes." He seals public controllers and services, not only non-public types.
- **`stephen-toub`:** The runtime team has "adopted a general policy that all non-public types that can be sealed should be".
- **`ms-learn`, against:** The Framework Design Guidelines say "DO NOT seal classes without having a good reason to do so."

The templates already fail the build on an unsealed non-public class, but no opinion states the rule, and nothing covers a public class.

## Why seal

**Sealing records a design decision.** Seemann doesn't rely on inheritance for reuse or extension, and seals to show it: "It doesn't have any immediate impact on the code, but it might make it clearer to other programmers that an explicit decision was made." ([Seemann: Pendulum swing: sealed by default](https://blog.ploeh.dk/2021/03/08/pendulum-swing-sealed-by-default/), 2021-03-08)

**Sealing lets the JIT and the compiler do more.** Toub gives two reasons. The first is that "virtual methods on a sealed type are more likely to be devirtualized by the runtime". The second is that "it can make type checks a lot faster". Meziantou measures both, along with array stores and array-to-span conversions, and adds a compile-time benefit: "With a sealed type, the compiler can detect invalid conversions and report warnings or errors". ([Toub: Performance Improvements in .NET 6](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-6/), 2021-08-17; [Meziantou: Performance benefits of sealed class in .NET](https://www.meziantou.net/performance-benefits-of-sealed-class.htm), 2022-03-21)

Meziantou's benchmarks ran on .NET 6 with BenchmarkDotNet 0.13.1, and the differences are fractions of a nanosecond per call. Treat performance as the second reason, not the first.

**Sealing is the choice you can undo.** Seemann: "While sealing an unsealed class is a breaking change, unsealing a sealed class isn't." Microsoft Learn's change rules agree: "DISALLOWED: Sealing a type that was previously unsealed". So a public type in a published library has to ship sealed, because it can't be sealed later. ([Microsoft Learn: Change rules for compatibility](https://learn.microsoft.com/dotnet/core/compatibility/library-change-rules), reviewed 2026-04-10)

## The disagreement, and the side to take

The Framework Design Guidelines disagree for public types: "DO NOT seal classes without having a good reason to do so. Sealing a class because you cannot think of an extensibility scenario is not a good reason." They also say to "CONSIDER using unsealed classes with no added virtual or protected members as a great way to provide inexpensive yet much appreciated extensibility to a framework." ([Microsoft Learn: Sealing](https://learn.microsoft.com/dotnet/standard/design-guidelines/sealing), [Microsoft Learn: Unsealed classes](https://learn.microsoft.com/dotnet/standard/design-guidelines/unsealed-classes), both reviewed 2008-10-22)

Take Meziantou's and Seemann's side, for three reasons:

- **The guidelines address framework authors.** Their reason is that "Framework users like to inherit from classes for various non-obvious reasons". Most code that follows this repository is an application, where the author can unseal a class the day a derived type is needed.
- **Seemann answers that passage by name.** He quotes the "CONSIDER" guideline and writes: "I can no longer agree with this guidance; I think it's poor advice." His reason is that "There are better ways to enable extensibility than through inheritance."
- **The pages date from 2008,** and both newer sources postdate them.

Toub's policy covers non-public types only. So the public half of the recommendation rests on `meziantou` and `mark-seemann`, and the non-public half on all three.

## What the analyzers enforce

Two rules report an unsealed class, and they cover different cases.

**CA1852** reports a type that "isn't accessible outside its assembly and has no subtypes within its containing assembly". It's off by default in .NET 10 and .NET 11, its fix is non-breaking, and it stops reporting in an assembly that has `InternalsVisibleToAttribute`, unless `ignore_internalsvisibleto` is set. ([Microsoft Learn: CA1852](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1852), reviewed 2026-11-13)

**MA0053,** from Meziantou.Analyzer, reports "any internal class that could be sealed", and has an option for public classes ([Meziantou: Performance benefits of sealed class in .NET](https://www.meziantou.net/performance-benefits-of-sealed-class.htm)):

```ini
[*.cs]
MA0053.public_class_should_be_sealed = true
```

I built a scratch project on [templates/.editorconfig](../templates/.editorconfig) and [templates/Directory.Build.props](../templates/Directory.Build.props), with SDK 11.0.100 and Meziantou.Analyzer 3.0.340, on 2026-11-28. These results are observations from that one build, not claims from a source, so they're **unsupported** until `resolve-research` repeats them:

| Declaration                                         | Templates as they are    | With the option above    |
| --------------------------------------------------- | ------------------------ | ------------------------ |
| `internal class` or `internal record`               | CA1852 and MA0053 errors | CA1852 and MA0053 errors |
| `internal class` with a `virtual` member            | CA1852 error             | CA1852 error             |
| `internal` class, assembly has `InternalsVisibleTo` | MA0053 error only        | MA0053 error only        |
| `public class` or `public record`                   | No diagnostic            | MA0053 error             |
| `public class` with a `virtual` member              | No diagnostic            | No diagnostic            |
| `public abstract class`                             | No diagnostic            | No diagnostic            |
| `public` class that derives from `Exception`        | No diagnostic            | No diagnostic            |

CA1852 is on in the templates because `dotnet_analyzer_diagnostic.severity = warning` raises it, and `TreatWarningsAsErrors` makes it an error.

So the option enforces the recommendation for public types, and leaves alone the declarations that announce a base type. The blog also documents `MA0053.class_with_virtual_member_shoud_be_sealed`, spelled that way. Leave it off, because a `virtual` member is how a class says it's designed for inheritance.

Meziantou.Analyzer 3.0.340 has no open advisory: `dotnet list package --vulnerable` reported none on 2026-11-28.

## A sample

```csharp
// The default: nothing is meant to derive from it.
public sealed class Basket
{
    private readonly List<decimal> _prices = [];

    public decimal Total => _prices.Sum();

    public void Add(decimal price) => _prices.Add(price);
}

// Designed for inheritance: abstract, with the member a derived type supplies.
public abstract class Shape
{
    public abstract double Area { get; }
}

public sealed class Circle(double radius) : Shape
{
    public override double Area => Math.PI * radius * radius;
}
```

Compiled on 2026-11-28 with SDK 11.0.100 and Meziantou.Analyzer 3.0.340, in a library project that uses the two template files above and the MA0053 option. Each type sat in its own file, under a file-scoped namespace, because MA0048 wants one type per file. With `sealed` removed from `Basket`, the build failed with MA0053.

## Where an unsealed class is right

- **A type designed as a base.** Mark it `abstract`, or `closed` when the derived types are a fixed set, as [csharp.md: Unions and closed hierarchies](../opinions/csharp.md#unions-and-closed-hierarchies) describes. Seemann keeps the same exception: "If something has to be a base class, that's still an option."
- **An EF Core entity that uses lazy-loading proxies.** EF Core lazy-loads a navigation that "must be `virtual` and on a class that can be inherited from". The same page describes loading without proxies, which "doesn't require entity types to be inherited from". ([Microsoft Learn: Lazy loading of related data](https://learn.microsoft.com/ef/core/querying/related-data/lazy), reviewed 2020-09-08)
- **A class that a mocking library replaces with a generated subclass.** This one is **unsupported**: no roster source read for this topic says it, and it rests on my own reading. Seemann's post points the other way, to an interface as the seam.

A test class needs no exception. With the option on, `just build-templates` failed on `public class TextExtensionsTests` with MA0053. With that class sealed, both template copies built, and their tests passed, on 2026-11-28.

## What this reveals about the repository

1. **[csharp.md](../opinions/csharp.md) has no opinion on sealing.** The templates enforce the non-public half through CA1852 and MA0053, so a rule fails builds with no opinion behind it. The page's only mention is in Unions and closed hierarchies, which says to seal each type derived from a closed class.
2. **[templates/.editorconfig](../templates/.editorconfig) doesn't set `MA0053.public_class_should_be_sealed`.** The public half of the recommendation needs it.
3. **[templates/projects/TextExtensionsTests.cs](../templates/projects/TextExtensionsTests.cs) declares an unsealed public class,** which fails the build once the option is on.
4. **Eight samples in `opinions/` declare an unsealed public class,** and one declares a sealed one:
   - `csharp.md`: `Sensor`, twice.
   - `logging.md`: `OrderService`. `datetime.md` has a class of the same name, sealed.
   - `testing.md`: `BasketTests`, and `TokenValidatorTests` twice.
   - `ui-frameworks.md`: `CounterTests` and `MainWindow`.

   I didn't compile these samples sealed. `CounterTests` and `MainWindow` derive from framework base types, which sealing doesn't affect, but `resolve-research` has to build each one.

**Recommended next step:** `resolve-research`, to promote all of it:

- Add a "Sealed classes" section to `opinions/csharp.md`, beside Unions and closed hierarchies and Records, and add `mark-seemann` and `stephen-toub` to its `sources`.
- Add the MA0053 option to `templates/.editorconfig`, and seal the template test class.
- Seal the eight samples.

No new opinion file is needed. No source from outside the roster supported the research, so there's no `vet-source` candidate.

**Source sweep note:** I searched `andrew-lock`, `ardalis`, `jon-skeet`, `khalid`, `milan-jovanovic`, and `steve-gordon` by site search for "sealed", and found no post on the question. I didn't read the other roster sources. Each quotation above was matched as a string against the page's text, fetched with `curl` on 2026-11-28.
